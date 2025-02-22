CREATE PROCEDURE GetAllUserTypes
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, UserType
    FROM Master_UserType
    ORDER BY UserType;
END