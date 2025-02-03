CREATE PROCEDURE SetUserStatus
    @UserId INT
AS
BEGIN
    UPDATE [User]
    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
    WHERE Id = @UserId;
END;
