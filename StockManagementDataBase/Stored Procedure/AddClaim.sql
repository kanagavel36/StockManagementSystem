CREATE PROCEDURE AddClaim
    @Name VARCHAR(100),
    @Description VARCHAR(255),
	@LastUpdatedBy VARCHAR(255)
AS
BEGIN
    -- Check if a claim with the same Name and Description already exists
    IF EXISTS (SELECT 1 FROM Claim WHERE Name = @Name)
    BEGIN
        -- If exists, return -1
        SELECT -1 AS ClaimId;
    END
    ELSE
    BEGIN
        -- If not exists, insert the new claim
        INSERT INTO Claim (Name, Description, IsActive,UpdatedBy)
        VALUES (@Name, @Description, 1,@LastUpdatedBy);

        -- Return the ClaimId of the newly inserted claim
        SELECT SCOPE_IDENTITY() AS ClaimId;
    END
END
