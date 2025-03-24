CREATE PROCEDURE EditUser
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
@UpdatedBy VARCHAR(255) = NULL -- Add this to track who updated the user.
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if the User exists
    IF NOT EXISTS (SELECT 1 FROM [User] WHERE Id = @UserId)
    BEGIN
        RAISERROR('User not found.', 16, 1);
        RETURN;
    END

    -- Check if the email is already used by another user (excluding the current user)
    IF EXISTS (SELECT 1 FROM [User] WHERE Email = @Email AND Id <> @UserId)
    BEGIN
        RAISERROR('Email already exists for another user.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @AddressId INT;

        -- Address Handling Logic
        IF @AddressContent IS NOT NULL AND @CityId IS NOT NULL AND @StateId IS NOT NULL AND @CountryId IS NOT NULL AND @Pincode IS NOT NULL
        BEGIN
            -- Check if an address already exists
            SELECT @AddressId = AddressId FROM [User] WHERE Id = @UserId;

            IF @AddressId IS NOT NULL
            BEGIN
                --Update the existing Address record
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
                --Insert a new address record
                INSERT INTO Address (Content, CityId, StateId, CountryId, Pincode)
                VALUES (@AddressContent, @CityId, @StateId, @CountryId, @Pincode);

                SET @AddressId = SCOPE_IDENTITY();
            END
        END
        ELSE IF @AddressContent IS NULL AND @CityId IS NULL AND @StateId IS NULL AND @CountryId IS NULL AND @Pincode IS NULL
        BEGIN
            -- Set AddressId to NULL if all address parameters are null
             SELECT @AddressId = AddressId FROM [User] WHERE Id = @UserId;

             IF @AddressId IS NOT NULL
             BEGIN
                -- Address exists, need to remove it
                 DELETE FROM Address WHERE Id = @AddressId;
             END

            SET @AddressId = NULL;
        END
        ELSE
        BEGIN
            RAISERROR('If providing address information, all fields (AddressContent, CityId, StateId, CountryId, Pincode) are required.', 16, 1);
            RETURN;
        END

        -- Update the User Table
        UPDATE [User]
        SET Name = @Name,
            MobileNumber = @MobileNumber,
            Email = @Email,
            UserTypeId = @UserTypeId,
            AddressId = @AddressId,
            UpdatedDate = GETUTCDATE(),
            UpdatedBy = @UpdatedBy  --Record who made the update
        WHERE Id = @UserId;

        -- Update User_Role Table (Clear existing and add new)
        DELETE FROM User_Role WHERE UserId = @UserId;

        IF @RoleIds IS NOT NULL AND @RoleIds <> ''
        BEGIN
            INSERT INTO User_Role (UserId, RoleId, IsActive)
            SELECT @UserId, value, 1
            FROM STRING_SPLIT(@RoleIds, ',');
        END

        COMMIT TRANSACTION;
        SELECT @UserId AS UserId;  -- Return the UserId upon successful update.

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