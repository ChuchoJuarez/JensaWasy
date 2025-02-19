IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_DataByGetPass' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_DataByGetPass;
END
GO
CREATE PROCEDURE SPS_DataByGetPass
(
@Control  as varchar(30),
@Type as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  

if @Type = 1
begin 
select * from Llegadas_registro where NumOperacion = @Control
end 
else 
begin 
select * from Llegadas_guias_registro where  Id_Registro = convert(int, @Control) 
end 

END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SPS_DataByGetPass TO Public;
GO