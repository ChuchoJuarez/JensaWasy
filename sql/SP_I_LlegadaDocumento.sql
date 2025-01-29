IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_I_LlegadaDocumento' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_I_LlegadaDocumento;
END
GO
CREATE PROCEDURE SP_I_LlegadaDocumento
(
@LlegadaId as int,
@TipoFile as int,
@Base64 as varchar(max),			
@FilenameDoc as varchar(200)
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  
		Insert into llegadas_files (
				[LlegadaId],
				[TipoFile],
				[Base64],			
				[FilenameDoc]
				)
				values (
					@LlegadaId,
					@TipoFile,
					@Base64,			
					@FilenameDoc
				)
				Select 1 as Exito, 'File Add successfully' as Descripcion
COMMIT TRANSACTION 
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_I_LlegadaDocumento TO Public;
GO