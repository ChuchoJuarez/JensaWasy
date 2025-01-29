IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_I_LlegadaGuia' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_I_LlegadaGuia;
END
GO
CREATE PROCEDURE SP_I_LlegadaGuia
(
	@Id_Registro as int,
	@NumGuia as varchar(50),
	@EsHazmat as int,			
	@EsInbon as int,
	@OSD as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  
		Insert into Llegadas_guias_registro (
				[Id_Registro],
				[NumGuia],
				[EsHazmat],			
				[EsInbon],
				[OSD]
				)
				values (
					@Id_Registro,
					@NumGuia,
					@EsHazmat,			
					@EsInbon,
					@OSD  
				)
				Select 1 as Exito, 'Tracking Add successfully' as Descripcion
COMMIT TRANSACTION 
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_I_LlegadaGuia TO Public;
GO