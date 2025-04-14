CREATE OR ALTER PROCEDURE EditUser
    @UserId INT,
    @Name VARCHAR(255),
    @MobileNumber VARCHAR(20),
    @Email VARCHAR(255),
    @UserTypeId INT,
    @CountryId INT = NULL,
    @StateId INT = NULL,
    @CityId INT = NULL,
    @AddressContent VARCHAR(255) = NULL,
    @Pincode VARCHAR(20) = NULL,
    @RoleIds VARCHAR(MAX) = NULL,
    @ProfileImageUrl VARCHAR(MAX) = NULL,
    @LastUpdatedBy VARCHAR(255) = NULL,
    @AadhaarNumber VARCHAR(12) = NULL,
    @PanNumber VARCHAR(10) = NULL,
    @BankAccountNumber VARCHAR(20) = NULL,
    @Password VARCHAR(300) = NULL,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if the user exists
    IF NOT EXISTS (SELECT 1 FROM [User] WHERE Id = @UserId)
    BEGIN
        SELECT -1 AS Result; -- User not found
        RETURN;
    END

    -- Check for email conflict
    IF EXISTS (SELECT 1 FROM [User] WHERE Email = @Email AND Id <> @UserId)
    BEGIN
        SELECT -2 AS Result; -- Email conflict
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @AddressId INT;

        -- Address logic
        IF @AddressContent IS NOT NULL AND @CityId IS NOT NULL AND @StateId IS NOT NULL AND @CountryId IS NOT NULL AND @Pincode IS NOT NULL
        BEGIN
            SELECT @AddressId = AddressId FROM [User] WHERE Id = @UserId;

            IF @AddressId IS NOT NULL
            BEGIN
                -- Update existing address
                UPDATE Address
                SET Content = @AddressContent,
                    CityId = @CityId,
                    StateId = @StateId,
                    CountryId = @CountryId,
                    Pincode = @Pincode
                WHERE Id = @AddressId;
            END
            ELSE
            BEGIN
                -- Insert new address
                INSERT INTO Address (Content, CityId, StateId, CountryId, Pincode)
                VALUES (@AddressContent, @CityId, @StateId, @CountryId, @Pincode);
                SET @AddressId = SCOPE_IDENTITY();
            END
        END
        ELSE IF @AddressContent IS NULL AND @CityId IS NULL AND @StateId IS NULL AND @CountryId IS NULL AND @Pincode IS NULL
        BEGIN
            -- Remove address if it exists
            SELECT @AddressId = AddressId FROM [User] WHERE Id = @UserId;
            IF @AddressId IS NOT NULL
            BEGIN
                DELETE FROM Address WHERE Id = @AddressId;
            END
            SET @AddressId = NULL;
        END
        ELSE
        BEGIN
            SELECT 0 AS Result; -- Address validation error
            RETURN;
        END

        -- Update User record
        UPDATE [User]
        SET Name = @Name,
            MobileNumber = @MobileNumber,
            Email = @Email,
            UserTypeId = @UserTypeId,
            AddressId = @AddressId,
            UpdatedDate = GETUTCDATE(),
            UpdatedBy = @LastUpdatedBy,
            ProfileImageUrl = @ProfileImageUrl,
            AadharNumber = @AadhaarNumber,
            PanNumber = @PanNumber,
            BankAccountNumber = @BankAccountNumber,
            Password = @Password,
            IsActive = @IsActive
        WHERE Id = @UserId;

        -- Update roles
        DELETE FROM User_Role WHERE UserId = @UserId;

        IF @RoleIds IS NOT NULL AND @RoleIds <> ''
        BEGIN
            INSERT INTO User_Role (UserId, RoleId, IsActive)
            SELECT @UserId, value, 1 FROM STRING_SPLIT(@RoleIds, ',');
        END

        COMMIT TRANSACTION;
        SELECT @UserId AS Result; -- Success
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Just return 0 on error (no RAISERROR)
        SELECT 0 AS Result;
        RETURN;
    END CATCH
END
