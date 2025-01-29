IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_FilesClientes' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_FilesClientes;
END
GO
CREATE PROCEDURE SP_UI_FilesClientes
(
@Id  as int,
@CompanyKey as varchar(20),
@FechaVigencia as varchar(20),
@Tipo as int,
@Base64 as varchar(Max),
@User as int,
@Del as int, 
@Interno as int =0
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  


if @Id =0
begin 
  DECLARE @EXIST INTEGER=0
		SELECT @EXIST= count(*) FROM FilesCliente WHERE 
		KeyCLiente=@CompanyKey and  TipoFile = @Tipo

		IF @EXIST=0
		begin 
		Insert into FilesCliente (KeyCLiente,	[Base64],	Fecha_vencimiento, User_reg, InternoAct,TipoFile)
		values (@CompanyKey,@Base64,@FechaVigencia,@User,@Interno,@Tipo)
		Select 1 as Exito, 'file add Successfully' as Descripcion
		end 
		else
		begin 
		update FilesCliente set 
				[Base64] =@Base64,
				Fecha_Vencimiento=@FechaVigencia,
				fecha_up = getdate(),
				User_Up = @User,
				InternoAct =@Interno
				where KeyCLiente =@CompanyKey and TipoFile= @Tipo ;
				Select 1 as Exito, 'Update file Successfully' as Descripcion
		end 	
end
else
begin 
if @Del=1
begin 
Delete from FilesCliente where id =@Id
Select 1 as Exito, 'Delete file Successfully' as Descripcion
end 
else 
begin 
update FilesCliente set 
				[Base64] =@Base64,
				Fecha_Vencimiento=@FechaVigencia,
				fecha_up = getdate(),
				User_Up = @User,
				InternoAct =@Interno
				where Id =@Id ;
				Select 1 as Exito, 'Update file Successfully' as Descripcion
end 
end 

END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_UI_UsuariosCliente TO Public;
GO