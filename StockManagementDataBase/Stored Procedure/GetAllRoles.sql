Create PROCEDURE GetAllRoles
AS
BEGIN
    SELECT Id, Name, Description,IsActive,LastUpdated,UpdatedBy LastUpdatedBy
    FROM Role
    ORDER BY LastUpdated DESC;
END;
