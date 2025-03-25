CREATE or Alter PROCEDURE LoginUser (
    @email VARCHAR(255),
    @password VARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT top 1
       id Userid
    FROM 
        [User]
    WHERE 
        email = @email 
        AND password = @password
        AND IsActive = 1;

END
GO