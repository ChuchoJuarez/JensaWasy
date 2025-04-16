IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_DataNumParte' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_DataNumParte;
END
GO
CREATE PROCEDURE SPS_DataNumParte
(
@NumParteID  as int,
@ClienteID as int,
@Type as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  

if @Type = 1
begin 
select top 1 * from [dbo].[NumPartes] where id = @NumParteID 
end 
else 
begin 
select * from [dbo].[NumPartes] where  cliente_id = @ClienteID
end 

END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SPS_DataNumParte TO Public;
GO