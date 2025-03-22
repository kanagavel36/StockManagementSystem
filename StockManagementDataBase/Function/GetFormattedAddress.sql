-- SQL Server Function
CREATE or alter FUNCTION GetFormattedAddress (
    @UserId INT
)
RETURNS VARCHAR(MAX)  -- Or NVARCHAR(MAX) if you have Unicode data
AS
BEGIN
    DECLARE @FormattedAddress VARCHAR(MAX);  -- Or NVARCHAR(MAX)

    SELECT @FormattedAddress =
        ISNULL(a.Content, '') +
        CASE WHEN a.Content IS NOT NULL THEN ', ' ELSE '' END +
        ISNULL(cty.city, '') +
        CASE WHEN cty.city IS NOT NULL THEN ', ' ELSE '' END +
        ISNULL(ste.State, '') +
        CASE WHEN ste.State IS NOT NULL THEN ', ' ELSE '' END +
        ISNULL(cy.country, '')
    FROM address a
    INNER JOIN city_master cty ON cty.id = a.CityId
    INNER JOIN state_master ste ON ste.id = a.StateId
    INNER JOIN country_master cy ON cy.id = a.countryid
    INNER JOIN [User] u ON u.AddressId = a.id
    WHERE u.id = @UserId;

    -- Remove trailing comma and space, if any
    IF @FormattedAddress LIKE '%, %'
        SET @FormattedAddress = LEFT(@FormattedAddress, LEN(@FormattedAddress) - 2);

    RETURN @FormattedAddress;
END;
GO

-- Example Usage:
--SELECT dbo.GetFormattedAddress(26);  -- Note the "dbo." prefix
