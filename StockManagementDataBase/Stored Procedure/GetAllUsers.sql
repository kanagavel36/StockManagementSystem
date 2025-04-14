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
		ut.Id AS TypeId,
        ut.UserType AS Type,
        up.DateDisplayFormat AS DateFormat,
        up.TimeZone AS TimeZone,
        dbo.GetFormattedAddress(u.id) AS UserAddress,
		a.Content AS AddressContent,  -- Added
		cty.Id AS CityId,          -- Added
        ste.Id AS StateId,        -- Added
        cy.Id AS CountryId,
        cty.city AS City,          -- Added
        ste.State AS State,        -- Added
        cy.country AS Country,      -- Added
		a.Pincode,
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
            SELECT
                '[' + COALESCE(
                    (
                        SELECT
                            STRING_AGG(
                                '{' +
                                '\"id\":' + CAST(RoleId AS VARCHAR(10)) + ',' +
                                '\"name\":\"' + REPLACE(RoleName, '"', '\"') + '\"' +
                                '}',
                                ','
                            ) WITHIN GROUP (ORDER BY RoleId)
                        FROM (
                            SELECT DISTINCT
                                ur.RoleId,
                                r.Name AS RoleName
                            FROM
                                User_Role ur
                            INNER JOIN [Role] r ON r.id = ur.RoleId
                            WHERE
                                ur.UserId = u.id
                        ) AS DistinctRoles
                    ),
                    ''
                ) + ']'
        ) AS SelectedRoles,
        (
            SELECT STRING_AGG(CAST(claimId AS VARCHAR(MAX)), ',') WITHIN GROUP (ORDER BY claimId)
              FROM (select Distinct c.id claimId from User_Role ur
            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
            INNER JOIN Claim c ON c.id = rcm.ClaimId
            WHERE ur.UserId = u.id) as distinctclaimIds
        ) AS ClaimIds,
        (
            SELECT  STRING_AGG(claimname, ',') WITHIN GROUP (ORDER BY claimname)
            FROM (select Distinct c.name claimname from User_Role ur
            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
            INNER JOIN Claim c ON c.id = rcm.ClaimId
            WHERE ur.UserId = u.id) as distinctclaimnames
        ) AS ClaimNames,
		 (
            SELECT
                '[' + COALESCE(
                    (
                        SELECT
                            STRING_AGG(
                                '{' +
                                '\"id\":' + CAST(claimId AS VARCHAR(10)) + ',' +
                                '\"name\":\"' + REPLACE(claimname, '"', '\"') + '\"' +
                                '}',
                                ','
                            ) WITHIN GROUP (ORDER BY claimId)
                        FROM (
                            SELECT DISTINCT
                                c.id AS claimId,
                                c.name AS claimname
                            FROM
                                User_Role ur
                            INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = ur.RoleId
                            INNER JOIN Claim c ON c.id = rcm.ClaimId
                            WHERE
                                ur.UserId = u.id
                        ) AS DistinctClaims
                    ),
                    ''
                ) + ']'
        ) AS SelectedClaims,
		U.profileImageUrl,
		U.AadharNumber,
		U.PanNumber,
		U.BankAccountNumber
		FROM 
        [User] u 
        INNER JOIN Master_UserType ut ON ut.id = u.UserTypeId 
        LEFT JOIN UserPreference up ON up.id = u.PreferenceId
		 LEFT JOIN Address a ON u.AddressId = a.id  -- Added for address details
    LEFT JOIN city_master cty ON cty.id = a.CityId  -- Added for city details
    LEFT JOIN state_master ste ON ste.id = a.StateId  -- Added for state details
    LEFT JOIN country_master cy ON cy.id = a.countryid 
ORDER BY UpdatedDate desc;
END;
