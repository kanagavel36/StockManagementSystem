CREATE PROCEDURE GetStatesByCountryId
    @CountryId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, State
    FROM state_master
    WHERE countryId = @CountryId
    ORDER BY State; -- Add ordering for better user experience
END;