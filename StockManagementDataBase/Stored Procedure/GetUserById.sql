CREATE PROCEDURE GetUserById
    @UserId INT
AS
BEGIN
    -- Select the claim details based on the provided claimId
    SELECT 
        Id,
        Name,
        MobileNumber,
        IsActive
    FROM [User]
    WHERE Id = @UserId
    -- Optional: You can add additional conditions if needed
END
