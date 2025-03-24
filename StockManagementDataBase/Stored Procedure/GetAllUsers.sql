CREATE OR ALTER PROCEDURE GetAllUsers
AS  
BEGIN  
    SELECT 
        u.id AS UserId,
        u.[name] AS UserName,
        u.email AS UserEmail,
        u.salary AS UserSalary,
        u.MobileNumber AS Mobile,
        u.[Password] AS Password,
        u.IsActive AS IsActive,
        u.UpdatedDate,
        u.UpdatedBy,
        ut.UserType AS Type,
        up.DateDisplayFormat AS DateFormat,
        up.TimeZone AS TimeZone,
        dbo.GetFormattedAddress(u.id) AS UserAddress,
        (
            SELECT STRING_AGG(CAST(RoleId AS VARCHAR(MAX)), ',') WITHIN GROUP (ORDER BY RoleId)
            FROM (SELECT DISTINCT RoleId FROM User_Role WHERE UserId = u.id) AS DistinctRoleIds
        ) AS RoleIds,
        (
            SELECT STRING_AGG(RoleName, ',') WITHIN GROUP (ORDER BY RoleName)
            FROM (SELECT DISTINCT r.Name AS RoleName
                  FROM User_Role ur
                  INNER JOIN [Role] r ON r.id = ur.RoleId
                  WHERE ur.UserId = u.id) AS DistinctRoleNames
        ) AS RoleNames,
        (
            SELECT STRING_AGG(CAST(c.Id AS VARCHAR(MAX)), ',') WITHIN GROUP (ORDER BY c.Id)
            FROM User_Role ur
            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
            INNER JOIN Claim c ON c.id = rcm.ClaimId
            WHERE ur.UserId = u.id
        ) AS ClaimIds,
        (
            SELECT STRING_AGG(c.Name, ',') WITHIN GROUP (ORDER BY c.Name)
            FROM User_Role ur
            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
            INNER JOIN Claim c ON c.id = rcm.ClaimId
            WHERE ur.UserId = u.id
        ) AS ClaimNames
    FROM 
        [User] u 
        INNER JOIN Master_UserType ut ON ut.id = u.UserTypeId 
        LEFT JOIN UserPreference up ON up.id = u.PreferenceId
    ORDER BY 
        u.id; -- Optional: Order the results by UserId
END;