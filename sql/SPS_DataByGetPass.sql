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
select * from Llegadas_registro where NumOperacion = @Control and isnull(salio,0) = 0
end 
else if @Type = 3

begin 
select * from Llegadas_registro where id = convert(int, @Control)  and isnull(salio,0) = 0
end 

else if @Type = 11

begin 
select * from Llegadas_registro where NumOperacion = @Control 
end 

else if @Type = 4

begin 
select lr.Id as 'ID',
lr.LlegadaId as 'GateID',
lr.FilenameDoc,
lr.[Base64] as B64,
td.Descripcion as 'Type',
lr.TipoFile
from [dbo].[llegadas_files] lr
left join [cto_tipo_filespass] td on lr.TipoFile = td.id
where  lr.llegadaid = convert(int, @Control) 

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