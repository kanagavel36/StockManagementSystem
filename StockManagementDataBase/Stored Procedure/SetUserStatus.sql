CREATE or alter PROCEDURE SetUserStatus
    @UserId INT,
	@LastUpdatedBy VARCHAR(300)='System'
AS
BEGIN
    UPDATE [User]
    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
	UpdatedBy = @LastUpdatedBy
    WHERE Id = @UserId;
END;