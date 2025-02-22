CREATE PROCEDURE AddRole
    @Name VARCHAR(50),
    @Description VARCHAR(255),
    @ClaimIds VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if a role with the same name already exists
    IF EXISTS (SELECT 1 FROM [Role] WHERE Name = @Name)
    BEGIN
        -- If exists, return an error code (e.g., -1)
        SELECT -1 AS RoleId;
        RETURN;
    END

        -- 1. Insert into Role table
        INSERT INTO Role (Name, Description,IsActive)
        VALUES (@Name, @Description,1);

        -- Get the newly inserted RoleId
        DECLARE @RoleId INT;
        SET @RoleId = SCOPE_IDENTITY();

        -- 2. Insert into RoleClaimMapping table (multiple claims)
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


        -- Return the newly created RoleId
        SELECT @RoleId AS RoleId;

END;