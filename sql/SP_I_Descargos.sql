IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_I_Descargos' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_I_Descargos;
END
GO
CREATE PROCEDURE SP_I_Descargos
(
@GatePass_id as int,
@User_id as int,
@Tipo as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  

if @Tipo = 0
begin 
Update Llegadas_registro set [Inicia_descargo] = getdate(), 
[User_ini_descargo] =@User_id
where id = @GatePass_id;
SELECT 1 AS Exito,  'Download started successfully' AS Descripcion;

end 
else 
begin 
Update Llegadas_registro set [Fecha_descargo] = getdate(),
[User_descargo] =@User_id,
[Descargada] = 1,
Vacia = 1
where id = @GatePass_id;
SELECT 1 AS Exito,  'Download completed successfully' AS Descripcion;

end 


END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
END CATCH;   

END
GO
GRANT EXEC ON SP_I_Descargos TO Public;
GO