IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_DataEntradaByControl' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_DataEntradaByControl;
END
GO
CREATE PROCEDURE SPS_DataEntradaByControl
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
select * from Entrada_Packlist where entrada = @Control
end 
else 
begin 
select u1.descripcion as u1txt, u2.descripcion as u2txt,* from inventariovivo 
left join cto_unidad u1 on u1.ID = inventariovivo.unidad
left join cto_unidad u2 on u2.ID = inventariovivo.unidad_bulto
where  no_control = @Control
end 

END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SPS_DataEntradaByControl TO Public;
GO