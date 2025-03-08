CREATE PROCEDURE GetAllCountries
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, country
    FROM country_master
    ORDER BY country; -- Add ordering for better user experience
END;