Alter PROCEDURE GetAllClaims
    @ExcludeInActive BIT = 0
AS
BEGIN
    SELECT Id, Name, Description,IsActive,LastUpdated,UpdatedBy LastUpdatedBy
    FROM Claim
	WHERE (@ExcludeInActive=0 OR IsActive = 1)
    ORDER BY LastUpdated DESC;
END;