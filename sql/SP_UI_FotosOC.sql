IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_FotosOC' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_FotosOC;
END
GO
CREATE PROCEDURE SP_UI_FotosOC
(
@Id  as int,
@OcID as int,
@Foto as varchar(Max),
@Comentario as varchar(250),
@User as int,
@Del as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  


if @Id =0
begin 

Insert into [OC_Fotos] (
			   [OcId]
			  ,[Foto], 
			  Comentario
			  ,[user_add]
				)
				values (
					@OcID,
					@Foto,
					@Comentario,
					@User
				)
				Select 1 as Exito, 'Photo Add successfully' as Descripcion
	

end 
else 

begin 

if @Del=1
begin 
Delete from [OC_Fotos] where id =@Id
Select 1 as Exito, 'Photo deleted successfully' as Descripcion
end 

else 
begin 
				 update [OC_Fotos] set 
			    [Foto] = @Foto,
				fecha_up = getdate(),
				Comentario = @Comentario,
				User_Up = @User
				where Id =@Id ;
				Select 1 as Exito, 'Photo user successfully' as Descripcion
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
GRANT EXEC ON SP_UI_FotosOC TO Public;
GO