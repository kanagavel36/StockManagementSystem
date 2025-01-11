CREATE PROCEDURE GetClaimById
    @ClaimId INT
AS
BEGIN
    -- Select the claim details based on the provided claimId
    SELECT 
        Id,
        Name,
        Description,
        IsActive
    FROM Claim
    WHERE Id = @ClaimId
    -- Optional: You can add additional conditions if needed
END
