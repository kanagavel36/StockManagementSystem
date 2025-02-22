CREATE PROCEDURE GetAllCountries
AS
BEGIN
    SELECT Id, country
    FROM country_master
    ORDER BY country; -- Add ordering for better user experience
END;