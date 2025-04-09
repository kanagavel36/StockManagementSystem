CREATE or alter PROCEDURE SetClaimStatus
    @ClaimId INT,
	@LastUpdatedBy VARCHAR(255)
AS
BEGIN
    UPDATE Claim
    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
	UpdatedBy =  @LastUpdatedBy
    WHERE Id = @ClaimId;
END;
