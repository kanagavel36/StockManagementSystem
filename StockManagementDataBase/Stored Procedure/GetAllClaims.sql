CREATE PROCEDURE GetAllClaims
AS
BEGIN
    SELECT Id, Name, Description,IsActive,LastUpdated,UpdatedBy LastUpdatedBy
    FROM Claim
    ORDER BY LastUpdated DESC;
END;
