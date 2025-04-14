CREATE OR ALTER PROCEDURE GetUserByIdOrEmail
    @UserId INT = NULL,
    @UserEmail VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Handle NULL or empty UserEmail
    IF @UserEmail IS NOT NULL AND LEN(@UserEmail) = 0
    BEGIN
        SET @UserEmail = NULL;  -- Treat empty string as NULL
    END

    -- Handle NULL or 0 UserId
    IF @UserId IS NOT NULL AND @UserId = 0
    BEGIN
        SET @UserId = NULL;  -- Treat 0 as NULL
    END


    SELECT
        u.id AS UserId,
        u.[name] AS UserName,
        u.email AS UserEmail,
        u.salary AS UserSalary,
        u.MobileNumber AS Mobile,
        u.[Password] AS Password,
        u.IsActive AS IsActive,
		u.ProfileImageUrl,
        u.UpdatedDate,
        u.UpdatedBy,
        ut.UserType AS Type,
        up.DateDisplayFormat AS DateFormat,
        up.TimeZone AS TimeZone,
        dbo.GetFormattedAddress(u.id) AS UserAddress,
        (
            SELECT STRING_AGG(CAST(RoleId AS VARCHAR(MAX)), ',') WITHIN GROUP (ORDER BY RoleId)
            FROM (SELECT DISTINCT RoleId FROM User_Role ur
                  INNER JOIN [Role] r ON r.id = ur.RoleId
                  WHERE ur.UserId = u.id and r.IsActive =1 and ur.IsActive=1) AS DistinctRoleIds
        ) AS RoleIds,
        (
            SELECT STRING_AGG(RoleName, ',') WITHIN GROUP (ORDER BY RoleName)
            FROM (SELECT DISTINCT r.Name AS RoleName
                  FROM User_Role ur
                  INNER JOIN [Role] r ON r.id = ur.RoleId
                  WHERE ur.UserId = u.id and r.IsActive =1 and ur.IsActive=1) AS DistinctRoleNames
        ) AS RoleNames,
        (
            SELECT STRING_AGG(CAST(c.Id AS VARCHAR(MAX)), ',') WITHIN GROUP (ORDER BY c.Id)
            FROM User_Role ur
            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
            INNER JOIN Claim c ON c.id = rcm.ClaimId
			INNER JOIN [ROLE] R on r.id=ur.RoleId
            WHERE ur.UserId = u.id AND ur.IsActive=1 and rcm.IsActive=1 and c.IsActive=1 and R.IsActive=1
        ) AS ClaimIds,
        (
            SELECT STRING_AGG(c.Name, ',') WITHIN GROUP (ORDER BY c.Name)
            FROM User_Role ur
            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
            INNER JOIN Claim c ON c.id = rcm.ClaimId
			INNER JOIN [ROLE] R on r.id=ur.RoleId
            WHERE ur.UserId = u.id AND ur.IsActive=1 and rcm.IsActive=1 and c.IsActive=1 AND R.ISActive=1
        ) AS ClaimNames
    FROM
        [User] u
        INNER JOIN Master_UserType ut ON ut.id = u.UserTypeId
        LEFT JOIN UserPreference up ON up.id = u.PreferenceId
    WHERE
        (@UserId IS NULL OR u.id = @UserId)
        AND (@UserEmail IS NULL OR u.email = @UserEmail)
		AND u.IsActive=1;

    -- Optional ORDER BY clause
    -- ORDER BY u.id;
END;