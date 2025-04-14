CREATE or alter PROCEDURE GetClaimsByRoleId
    @RoleId INT,
    @ExcludeInActive BIT = 0
AS
BEGIN
    SELECT Id, Name, Description,IsActive,LastUpdated,UpdatedBy LastUpdatedBy
    FROM Claim
	WHERE (@ExcludeInActive=0 OR IsActive = 1) and Id in (select ClaimId from RoleClaimMapping where RoleId = @RoleId and IsActive=1)
    ORDER BY LastUpdated DESC;
END; 