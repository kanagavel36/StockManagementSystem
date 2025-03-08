CREATE PROCEDURE GetCitiesByStateId
    @StateId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, City
    FROM city_master
    WHERE StateId = @StateId
    ORDER BY City; -- Add ordering for better user experience
END;