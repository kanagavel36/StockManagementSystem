CREATE or alter PROCEDURE AddUser  
    @Name VARCHAR(255),  
    @MobileNumber VARCHAR(20),  
    @Email VARCHAR(255),  
    @UserTypeId INT,  
    @CountryId INT,  
    @StateId INT,  
    @CityId INT,  
    @AddressContent VARCHAR(255),  
    @Pincode VARCHAR(20),  
    @RoleIds VARCHAR(MAX) = NULL,
	@ProfileImageUrl VARCHAR(MAX),
	@LastUpdatedBy VARCHAR(MAX),
    @AadhaarNumber VARCHAR(12),
    @PanNumber VARCHAR(10),
    @BankAccountNumber VARCHAR(20),
	@Password VARCHAR(300)
AS  
BEGIN  
    SET NOCOUNT ON;  
  
    IF EXISTS (SELECT 1 FROM [User] WHERE Email = @Email)  
    BEGIN  
        SELECT -1 AS UserId;  
        RETURN;  
    END  
  
    BEGIN TRANSACTION;  
  
    BEGIN TRY  
        DECLARE @AddressId INT;  
  
        -- Improved Address Handling Logic  
       IF @AddressContent IS NOT NULL AND @CityId IS NOT NULL AND @StateId IS NOT NULL AND @CountryId IS NOT NULL AND @Pincode IS NOT NULL  
       BEGIN  
           INSERT INTO Address (Content, CityId, StateId, CountryId, Pincode)  
           VALUES (@AddressContent, @CityId, @StateId, @CountryId, @Pincode);  
  
           SET @AddressId = SCOPE_IDENTITY();  
       END  
       ELSE IF @AddressContent IS NULL AND @CityId IS NULL AND @StateId IS NULL AND @CountryId IS NULL AND @Pincode IS NULL  
       BEGIN  
            SET @AddressId = NULL;  
       END  
       ELSE  
       BEGIN  
          RAISERROR('If providing address information, all fields (AddressContent, CityId, StateId, CountryId, Pincode) are required.', 16, 1);  
          RETURN;  
       END  
  
        INSERT INTO [User] (
            Name, MobileNumber, Email, UserTypeId, AddressId,
            UpdatedBy, UpdatedDate, IsActive, ProfileImageUrl,
            AadharNumber, PanNumber, BankAccountNumber,Password
        )  
        VALUES (
            @Name, @MobileNumber, @Email, @UserTypeId, @AddressId,
            @LastUpdatedBy, GETUTCDATE(), 1, @ProfileImageUrl,
            @AadhaarNumber, @PanNumber, @BankAccountNumber,@Password
        );  
  
        DECLARE @UserId INT;  
        SET @UserId = SCOPE_IDENTITY();  
  
        IF @RoleIds IS NOT NULL AND @RoleIds <> ''  
        BEGIN  
            INSERT INTO User_Role (UserId, RoleId, IsActive)  
            SELECT @UserId, value, 1  
            FROM STRING_SPLIT(@RoleIds, ',');  
        END  
  
        COMMIT TRANSACTION;  
        SELECT @UserId AS UserId;  
    END TRY  
    BEGIN CATCH  
        IF @@TRANCOUNT > 0  
            ROLLBACK TRANSACTION;  
  
        -- Log the error  
        DECLARE @ErrorMessage NVARCHAR(4000);  
        DECLARE @ErrorSeverity INT;  
        DECLARE @ErrorState INT;  
  
        SELECT  
            @ErrorMessage = ERROR_MESSAGE(),  
            @ErrorSeverity = ERROR_SEVERITY(),  
            @ErrorState = ERROR_STATE();  
  
        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);  
  
        RETURN;  
    END CATCH  
END