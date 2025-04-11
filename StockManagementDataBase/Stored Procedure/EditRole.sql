 CREATE PROCEDURE EditRole
    @RoleId INT,
    @RoleName VARCHAR(50),
    @RoleDescription VARCHAR(255),
    @IsActive BIT,
    @ClaimIds VARCHAR(MAX),
     @LastUpdatedBy VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if the role exists
    IF NOT EXISTS (SELECT 1 FROM [Role] WHERE Id = @RoleId)
    BEGIN
        -- If not exists, return -1 indicating the role wasn't found
        SELECT -1 AS Result;
        RETURN;
    END

    -- Check if a role with the same name already exists (excluding the current role)
    IF EXISTS (SELECT 1 FROM [Role] WHERE Name = @RoleName AND Id <> @RoleId)
    BEGIN
        -- If a role with the same name exists (other than the one being updated), return -2 indicating a conflict
        SELECT -2 AS Result;
        RETURN;
    END
    BEGIN TRY
        -- Update the Role table
        UPDATE Role
        SET
            Name = @RoleName,
            Description = @RoleDescription,
            IsActive = @IsActive,
            UpdatedBy = @LastUpdatedBy
        WHERE
            Id = @RoleId;

        -- Handle RoleClaimMapping updates

        -- 1. Delete existing RoleClaimMapping records for this role
        DELETE FROM RoleClaimMapping
        WHERE RoleId = @RoleId;

        -- 2. Insert new RoleClaimMapping records (if ClaimIds are provided)
        IF @ClaimIds IS NOT NULL AND @ClaimIds <> ''
        BEGIN
            -- Split the comma-separated ClaimIds string into a table
            DECLARE @ClaimIdsTable TABLE (ClaimId INT);

            -- Insert each ClaimId into the table
            INSERT INTO @ClaimIdsTable (ClaimId)
            SELECT value
            FROM STRING_SPLIT(@ClaimIds, ',');  -- Requires SQL Server 2016+

            -- Insert RoleClaimMapping records for each ClaimId
            INSERT INTO RoleClaimMapping (RoleId, ClaimId, IsActive)
            SELECT @RoleId, ClaimId, 1
            FROM @ClaimIdsTable;
        END

        -- Return the RoleId to indicate success
        SELECT @RoleId AS Result;
    END TRY
    BEGIN CATCH
         --If error occurred, return an error code (e.g., 0)
         SELECT 0 AS Result;
    END CATCH
END;
GO