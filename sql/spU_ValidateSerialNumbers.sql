IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spU_ValidateSerialNumbers' AND type = 'P')
BEGIN
	DROP PROCEDURE spU_ValidateSerialNumbers;
END
GO
CREATE PROCEDURE spU_ValidateSerialNumbers
(	
	@opcion VARCHAR(1) = '', ---P: Physical, I: Invoice
	@control VARCHAR(50) = '',
	@bodega INT = 0,
	@linea INT = 0,
	@caja VARCHAR(20) = '',
	@trackingBOL VARCHAR(40) = '',
	@gps VARCHAR(40) = '',
	@packing VARCHAR(25) = '',
	@usuario  INT = 0
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY 
	IF @opcion = 'P'
	BEGIN
		UPDATE Salidas set date_end_validateSNP = GETDATE(), user_validateSNP = @usuario
		WHERE no_control = @control AND bodega = @bodega
	END
	ELSE
	BEGIN
		UPDATE Salidas set date_end_validateSNI = GETDATE(), user_validateSNI = @usuario, linea = @linea, caja = @caja, 
		trackingBOL = @trackingBOL, gps = @gps, packing = @packing
		WHERE no_control = @control AND bodega = @bodega
	END	

	Select 1 as Exito, 'Validate Successfully' as Descripcion
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON spU_ValidateSerialNumbers TO Public;
GO