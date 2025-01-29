IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_FilesRb' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_FilesRb;
END
GO
CREATE PROCEDURE SP_UI_FilesRb
(
@Id  as int,
@DocId as varchar(20),
@FormCode as varchar(20),
@FormContent as varchar(Max),
@FileName as varchar(20),
@User_add as int,
@Del as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  


if @Id =0
begin 
Insert into documentos (DocType,	DocId,	FormCode, FormContent, FileName,MIMEType,User_add,Origen)
		values ('ENTRY',@DocId,'RBS'+@FormCode,@FormContent,@FileName,'application/pdf',@User_add,1)
			Select 1 as Exito, 'File register Successfully' as Descripcion
end
else
begin 
if @Del=1
begin 
Delete from documentos where id =@Id
Select 1 as Exito, 'Delete file Successfully' as Descripcion
end 
else 
begin 
update documentos set 
				FormContent =@FormContent,
				FormCode=@FormCode,
				FileName = @FileName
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
GRANT EXEC ON SP_UI_FilesRb TO Public;
GO