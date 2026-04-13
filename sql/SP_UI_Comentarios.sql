IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_Comentarios' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_Comentarios;
END
GO
CREATE PROCEDURE SP_UI_Comentarios
(
@Id  as int,
@GtID as int,
@OtID as int,
@Coment as varchar(max),
@User as int,
@Del as int,
@Typo as varchar(3)
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  


if @Id =0
begin 
		Insert into [Comentarios_GateOutPass] (
	   [Gt_Id]
      ,[Ot_Id]
      ,[Comentario]
      ,[User_id],
	  Typo
				)
				values (
			@GtID ,
			@OtID,
			@Coment,
			@User,
			@Typo
				)
				Select 1 as Exito, 'Comment Add successfully' as Descripcion	

end 
else 

begin 

if @Del=1
begin 
Delete from [Comentarios_GateOutPass] where id =@Id
Select 1 as Exito, 'Comment deleted successfully' as Descripcion
end 

else 
begin 
				 update [Comentarios_GateOutPass] set 
			 [Gt_Id] = @GtID ,
			[Ot_Id]  = @OtID,
			[Comentario] = @Coment,
				fecha_up = getdate(),
				User_Up = @User
				where Id =@Id ;
				Select 1 as Exito, 'Updated comment successfully' as Descripcion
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
GRANT EXEC ON SP_UI_Comentarios TO Public;
GO