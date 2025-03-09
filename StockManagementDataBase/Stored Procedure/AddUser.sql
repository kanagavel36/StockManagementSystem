ALTER PROCEDURE AddUser ( -- Changed from CREATE to ALTER. If this is the first time creation use CREATE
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
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if a user with the same Email already exists
    IF EXISTS (SELECT 1 FROM [User] WHERE Email = @Email)
    BEGIN
        -- If exists, return -1
        SELECT -1 AS UserId;
        RETURN; -- Exit the procedure
    END

    -- Transaction to ensure atomicity
    BEGIN TRANSACTION;

    BEGIN TRY
        -- 1. Insert into Address Table
        INSERT INTO Address (Content, CityId, StateId, CountryId, Pincode)
        VALUES (@AddressContent, @CityId, @StateId, @CountryId, @Pincode);

        -- Get the newly inserted AddressId
        DECLARE @AddressId INT;
        SET @AddressId = SCOPE_IDENTITY();

        -- 2. Insert into User Table
        INSERT INTO [User] (Name, MobileNumber, Email, Salary, UserTypeId, PreferenceId, AddressId, [UpdatedBy], UpdatedDate, [Password], IsActive)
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
            /*
               For older versions of SQL Server, replace STRING_SPLIT with a compatible function.
               Here is an example of a user defined function that replicates STRING_SPLIT:

            CREATE FUNCTION dbo.SplitString (
                @stringToSplit VARCHAR(MAX),
                @delimiter VARCHAR(1)
            )
            RETURNS @output TABLE(value VARCHAR(MAX))
            BEGIN
                DECLARE @name VARCHAR(255)
                DECLARE @pos INT

                WHILE CHARINDEX(@delimiter, @stringToSplit) > 0
                BEGIN
                    SELECT @pos  = CHARINDEX(@delimiter, @stringToSplit)
                    SELECT @name = SUBSTRING(@stringToSplit, 1, @pos-1)

                    INSERT INTO @output (value) VALUES (@name)

                    SELECT @stringToSplit = SUBSTRING(@stringToSplit, @pos+1, LEN(@stringToSplit)-@pos)
                END

                INSERT INTO @output (value) VALUES (@stringToSplit)

                RETURN
            END
            */

            -- Insert User_Role records for each RoleId
            INSERT INTO User_Role (UserId, RoleId, IsActive)
            SELECT @UserId, RoleId, 1
            FROM @RoleIdsTable;
        END

        -- If everything is successful, commit the transaction
        COMMIT TRANSACTION;

        -- Return the newly created UserId
        SELECT @UserId AS UserId;
    END TRY
    BEGIN CATCH
        -- If any error occurred, rollback the transaction
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Raise an error
        THROW;
        --Or, return a specific error code
        --SELECT -2 AS UserId; -- Or some other error code.
    END CATCH
END