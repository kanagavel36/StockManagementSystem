CREATE PROCEDURE SetClaimStatus
    @ClaimId INT
AS
BEGIN
    UPDATE Claim
    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
    WHERE Id = @ClaimId;
END;
