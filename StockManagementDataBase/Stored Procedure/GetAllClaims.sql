CREATE PROCEDURE GetAllClaims
AS
BEGIN
    SELECT Id, Name, Description
    FROM Claim
    WHERE IsActive = 1;
END;
