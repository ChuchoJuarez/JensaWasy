IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_UsuariosCliente' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_UsuariosCliente;
END
GO
CREATE PROCEDURE SP_UI_UsuariosCliente
(
@Id  as int,
@Nombre as varchar(50),
@CompanyKey as varchar(20),
@UserN as varchar(8),
@Clave as varchar(8),
@Tipo as int,
@Nivel as int,
@Interno as int,
@Area as int,
@Oficina as int,
@Email as varchar(50),
@Cel as varchar(25),
@Activo as int,
@User as int,
@Del as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  


if @Id =0
begin 

        DECLARE @EXIST INTEGER=0
		SELECT @EXIST= count(*) FROM Usuarios_Cliente WHERE 
		Email=@Email 

		IF @EXIST=0
		begin 
		Insert into Usuarios_Cliente (
				Nombre,
				KeyCompany,
				UserN,
				Clave,			
				Tipo,
				Nivel,
				Interno,
				Area,
				Oficina,
				User_Reg,
				Activo,
				Email,
				Cel
				)
				values (
				@Nombre,
				@CompanyKey,
				@UserN,
				@Clave,				
				@Tipo,
				@Nivel,
				@Interno,
				@Area,
				@Oficina,
				@User,
				@Activo,
				@Email,	
				@Cel
				)
				Select 1 as Exito, 'User Add successfully' as Descripcion
		end 
		else
		begin 		
			Select 0 as Exito, 'This email added previously, please verify with the system administrator' as Descripcion
		end 
				

end 
else 

begin 

if @Del=1
begin 
Delete from Usuarios_Cliente where id =@Id
Select 1 as Exito, 'User deleted successfully' as Descripcion
end 

else 
begin 
				 update Usuarios_Cliente set 
				Nombre =@Nombre,
				UserN=@UserN,
				Clave=@Clave,			
				Tipo=@Tipo,
				Nivel=@Nivel,
				Interno=@Interno,
				Area=@Area,
				Oficina=@Oficina,
				Activo=@Activo,
				Email=@Email,
				Cel=@Cel,
				fecha_up = getdate(),
				User_Up = @User
				where Id =@Id ;
				Select 1 as Exito, 'Updated user successfully' as Descripcion
end    

end 
COMMIT TRANSACTION 
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_UI_UsuariosCliente TO Public;
GO