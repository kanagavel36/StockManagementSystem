Create or alter PROCEDURE GetAllRoles
 @ExcludeInActive BIT = 0
AS
BEGIN
    SELECT Id, Name, Description,IsActive,LastUpdated,UpdatedBy LastUpdatedBy
    FROM Role
	WHERE (@ExcludeInActive=0 OR IsActive = 1)
    ORDER BY LastUpdated DESC;
END;