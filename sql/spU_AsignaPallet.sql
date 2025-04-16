IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spU_AsignaPallet' AND type = 'P')
BEGIN
	DROP PROCEDURE spU_AsignaPallet;
END
GO
CREATE PROCEDURE spU_AsignaPallet
(
   @noControl VARCHAR (25) = '',
   @NoParte VARCHAR (35) = '',
   @CantidaSalida float = 0,
   @BodegaId int= 0,
    @Pallet VARCHAR (40) = '',
	@noControle VARCHAR (25) = ''
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY 
	UPDATE inventarioDesalida set no_Pallet =@Pallet
	WHERE no_controls = @noControl AND no_parte = @NoParte AND
	cantidad_salida = @CantidaSalida and bodega = @BodegaId and  no_controle = @noControle

	UPDATE Pallets SET no_controls=@noControl where no_pallet=@Pallet
	Select 1 as Exito, 'Pallet asigned sucessfully' as Descripcion
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   
END
GO
GRANT EXEC ON spU_AsignaPallet TO Public;
GO