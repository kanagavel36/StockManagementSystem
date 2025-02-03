CREATE PROCEDURE AddUser
    @Name VARCHAR(100),
    @MobileNumber VARCHAR(255)
AS
BEGIN
    -- Check if a claim with the same Name and Description already exists
    IF EXISTS (SELECT 1 FROM [User] WHERE Name = @Name AND MobileNumber = @MobileNumber)
    BEGIN
        -- If exists, return -1
        SELECT -1 AS UserId;
    END
    ELSE
    BEGIN
        -- If not exists, insert the new claim
        INSERT INTO [User] (Name,MobileNumber, IsActive)
        VALUES (@Name, @MobileNumber, 1);

        -- Return the ClaimId of the newly inserted claim
        SELECT SCOPE_IDENTITY() AS UserId;
    END
END
