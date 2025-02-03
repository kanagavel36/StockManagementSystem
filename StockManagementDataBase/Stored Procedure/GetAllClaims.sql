CREATE PROCEDURE GetAllClaims
AS
BEGIN
    SELECT Id, Name, Description,IsActive,LastUpdated
    FROM Claim
    ORDER BY LastUpdated DESC;
END;
