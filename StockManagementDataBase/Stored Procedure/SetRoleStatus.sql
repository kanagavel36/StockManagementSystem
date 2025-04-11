-- Updated Stored Procedure
CREATE OR ALTER PROCEDURE SetRoleStatus
    @RoleId INT,
    @LastUpdatedBy VARCHAR(255)
AS
BEGIN
    UPDATE Role
    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
	UpdatedBy =  @LastUpdatedBy
    WHERE Id = @RoleId;
END;