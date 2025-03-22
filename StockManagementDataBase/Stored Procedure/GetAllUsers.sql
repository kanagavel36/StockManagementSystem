CREATE or alter PROCEDURE GetAllUsers
AS  
BEGIN  
   SELECT 
	   u.id UserId,
       u.[name] UserName,
       u.email UserEmail,
       u.salary UserSalary,
       u.MobileNumber Mobile,
       u.[Password] Password,
	   u.IsActive IsActive,
	   u.UpdatedDate ,
	   u.UpdatedBy,
	   ut.UserType Type,
       up.DateDisplayFormat DateFormat,
       up.TimeZone TimeZone,
       (SELECT dbo.GetFormattedAddress(u.id)) AS UserAddress,
       STRING_AGG(r.id, ',') AS RoleIds,
       STRING_AGG(r.Name, ',') AS RoleNames,
       STRING_AGG(c.Id, ',') AS ClaimIds,
       STRING_AGG(c.name, ',') AS ClaimNames
   FROM 
       [User] u 
       INNER JOIN Master_UserType ut ON ut.id = u.UserTypeId 
       LEft JOIN UserPreference up ON up.id = u.PreferenceId
       INNER JOIN User_Role ur ON ur.UserId = u.id
       INNER JOIN [Role] r ON r.id = ur.RoleId
       INNER JOIN RoleClaimMapping rcm ON rcm.RoleId = r.id 
       INNER JOIN claim c ON c.id = rcm.ClaimId
  GROUP BY 
    u.[name],
 u.email,
       u.salary,
       u.MobileNumber,
       u.[Password],
	   u.IsActive,
	   u.UpdatedDate,
	   u.UpdatedBy,
       ut.UserType,
       up.DateDisplayFormat,
       up.TimeZone,
       u.id; -- Include u.id in GROUP BY for dbo.GetFormattedAddress(u.id)
END;