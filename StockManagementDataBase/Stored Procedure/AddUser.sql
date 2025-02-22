CREATE PROCEDURE AddUser
   @Name VARCHAR(255),
    @MobileNumber VARCHAR(20),
    @UserTypeId INT,
    @Email VARCHAR(255),
    @Salary DECIMAL(18,2) = NULL, --Allowing null so this is optional.
    @PreferenceId INT = NULL,
    @AddressContent VARCHAR(255),
    @CityId INT,
    @StateId INT,
    @CountryId INT,
    @Pincode VARCHAR(20),
    @UpdatedBy VARCHAR(255) = NULL,
    @Password VARCHAR(255) = NULL,
    @RoleIds VARCHAR(MAX) = NULL -- Comma-separated list of RoleIds
AS
BEGIN
    SET NOCOUNT ON; -- Improves performance

    -- Check if a user with the same Email already exists
    IF EXISTS (SELECT 1 FROM [User] WHERE Email = @Email)
    BEGIN
        -- If exists, return -1
        SELECT -1 AS UserId;
        RETURN; -- Exit the procedure
    END

 
        -- 1. Insert into Address Table
        INSERT INTO Address (Content, CityId, StateId, CountryId, Pincode)
        VALUES (@AddressContent, @CityId, @StateId, @CountryId, @Pincode);

        -- Get the newly inserted AddressId
        DECLARE @AddressId INT;
        SET @AddressId = SCOPE_IDENTITY();

        -- 2. Insert into User Table
        INSERT INTO [User] (Name, MobileNumber, Email, Salary, UserTypeId, PreferenceId, AddressId, [UpdatedBy], [UpdatedDate], [Password], IsActive)
        VALUES (@Name, @MobileNumber, @Email, @Salary, @UserTypeId, @PreferenceId, @AddressId, @UpdatedBy, GETUTCDATE(), @Password, 1);

        -- Get the newly inserted UserId
        DECLARE @UserId INT;
        SET @UserId = SCOPE_IDENTITY();


        -- 3. Assign Roles to User (Multiple Roles)
        IF @RoleIds IS NOT NULL AND @RoleIds <> ''
        BEGIN
            -- Split the comma-separated RoleIds string into a table
            DECLARE @RoleIdsTable TABLE (RoleId INT);

            -- Insert each RoleId into the table
            INSERT INTO @RoleIdsTable (RoleId)
            SELECT value
            FROM STRING_SPLIT(@RoleIds, ',');  -- Requires SQL Server 2016+

            -- Insert User_Role records for each RoleId
            INSERT INTO User_Role (UserId, RoleId, IsActive)
            SELECT @UserId, RoleId, 1
            FROM @RoleIdsTable;
        END
End