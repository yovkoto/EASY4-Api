ALTER PROCEDURE GetBrandByKey
	@Key NVARCHAR(20)
AS 
BEGIN
	SET NOCOUNT ON;
	--this are the product for the brand
	SELECT products.*
	FROM epm.Brand AS brand
	LEFT JOIN epm.Product AS products ON brand.Id = products.BrandId
	WHERE brand.[Key] = @Key

	--this is the hardware
	SELECT hardware.*
	FROM epm.Brand AS brand
	JOIN epm.Hardware as hardware ON brand.Id = hardware.BrandId
	WHERE brand.[Key] = @Key

	--this are the options
	SELECT [options].*
	FROM epm.Brand AS brand
	JOIN epm.[Option] as options ON brand.Id = options.BrandId
	WHERE brand.[Key] = @Key

END