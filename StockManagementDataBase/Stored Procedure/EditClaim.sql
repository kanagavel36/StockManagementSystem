CREATE PROCEDURE EditClaim
    @Id INT,
    @Name VARCHAR(100),
    @Description VARCHAR(255),
    @IsActive BIT,
    @LastUpdatedBy VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON; -- Suppress row count messages

    -- Check if the claim with the given Id exists
    IF NOT EXISTS (SELECT 1 FROM Claim WHERE Id = @Id)
    BEGIN
        -- If not exists, return -1 indicating the claim wasn't found
        SELECT -1 AS Result;
        RETURN;
    END

    -- Check if a claim with the same Name already exists (excluding the current claim)
    IF EXISTS (SELECT 1 FROM Claim WHERE Name = @Name AND Id <> @Id)
    BEGIN
        -- If a claim with the same name exists (other than the one being updated), return -2 indicating a conflict
        SELECT -2 AS Result;
        RETURN;
    END

    -- If the claim exists and there's no name conflict, update the claim
    UPDATE Claim
    SET
        Name = @Name,
        Description = @Description,
        IsActive = @IsActive,
        LastUpdated = GETUTCDATE(), -- Update the timestamp,
        UpdatedBy = @LastUpdatedBy
    WHERE
        Id = @Id;

    -- Return the Id of the updated claim to indicate success
    SELECT @Id AS Result;
END