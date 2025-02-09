CREATE PROCEDURE AddUser
   @Name VARCHAR(50),
    @MobileNumber VARCHAR(12),
    @UserTypeId INT,
    @Email VARCHAR(20)
AS
BEGIN
    -- Check if a user with the same Name and MobileNumber already exists
    IF EXISTS (SELECT 1 FROM [User] WHERE Name = @Name AND MobileNumber = @MobileNumber )
    BEGIN
        -- If exists, return -1
        SELECT -1 AS UserId;
    END
    ELSE
    BEGIN
        -- If not exists, insert the new user
        INSERT INTO [User] (Name,MobileNumber,Email,UserTypeId, IsActive, UpdatedDate)
        VALUES (@Name, @MobileNumber, @Email,@UserTypeId,1,GETDATE());

        -- Return the UserId of the newly inserted user
        SELECT SCOPE_IDENTITY() AS UserId;
    END
END
GO