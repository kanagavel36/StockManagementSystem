-- Updated Stored Procedure
CREATE OR ALTER PROCEDURE SetRoleStatus
    @RoleId INT,
    @IsActive BIT
AS
BEGIN
    UPDATE Role
    SET IsActive = @IsActive
    WHERE Id = @RoleId;
END;