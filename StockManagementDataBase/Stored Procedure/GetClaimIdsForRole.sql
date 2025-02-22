CREATE or alter PROCEDURE GetClaimIdsForRole
@RoleId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ClaimId
    FROM RoleClaimMapping
    WHERE RoleId = @RoleId AND IsActive = 1; -- Or remove IsActive condition if you want all claim IDs, regardless of their individual active status
END;
GO