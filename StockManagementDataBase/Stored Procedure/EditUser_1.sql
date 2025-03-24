CREATE OR ALTER PROCEDURE EditUser
    @UserId INT,
    @Name VARCHAR(255) = NULL,
    @MobileNumber VARCHAR(20) = NULL,
    @Email VARCHAR(255) = NULL,
    @UserTypeId INT = NULL,
    @RoleIds VARCHAR(MAX) = NULL,
    @Salary DECIMAL(18,2) = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if the user exists
    IF NOT EXISTS (SELECT 1 FROM [User] WHERE Id = @UserId)
    BEGIN
        RAISERROR('User not found.', 16, 1);
        RETURN;
    END

    -- Check for duplicate email (excluding the current user)
    IF EXISTS (SELECT 1 FROM [User] WHERE Email = @Email AND Id <> @UserId)
    BEGIN
        RAISERROR('Email already exists for another user.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @AddressId INT;

        -- Address Handling Logic
        -- Fetch existing AddressId
        SELECT @AddressId = AddressId FROM [User] WHERE Id = @UserId;

        -- Update User Table
        UPDATE [User]
        SET
            Name = ISNULL(@Name, Name),
            MobileNumber = ISNULL(@MobileNumber, MobileNumber),
            Email = ISNULL(@Email, Email),
            UserTypeId = ISNULL(@UserTypeId, UserTypeId),
            AddressId = @AddressId,
            UpdatedDate = GETUTCDATE(),
            Salary = ISNULL(@Salary, Salary),
            IsActive = ISNULL(@IsActive, IsActive)
        WHERE Id = @UserId;


        -- Update User Roles
        -- 1. Delete existing roles
        DELETE FROM User_Role WHERE UserId = @UserId;

        -- 2. Insert new roles if provided
        IF @RoleIds IS NOT NULL AND @RoleIds <> ''
        BEGIN
            INSERT INTO User_Role (UserId, RoleId, IsActive)
            SELECT @UserId, value, 1
            FROM STRING_SPLIT(@RoleIds, ',');
        END

        COMMIT TRANSACTION;
        SELECT @UserId AS UserId; -- Return the updated user ID.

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