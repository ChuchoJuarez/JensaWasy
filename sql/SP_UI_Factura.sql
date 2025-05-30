IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_Factura' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_Factura;
END
GO
CREATE PROCEDURE SP_UI_Factura
(
@Id  as int,
@Folio as varchar(15),
@Cliente as int,
@Total as float,
@Fecha_Pago as varchar(20),
@Pagada as int,
@Cancelada as int,
@Fecha_Cancela as int,
@MotivoCancelada as varchar(255),
@User as int,
@Del as int,
@Sel as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  
if @Id =0
begin 


Insert into Invoice_ws (
					[Folio],
					[Cliente],
					[Total],
					[User_add]	
				)
				values (
				@Folio,
				@Cliente,
				@Total,				
				@User)
				SELECT @ID = SCOPE_IDENTITY()
				Select 1 as Exito, convert(varchar(10),@ID)+ '-Invoice '+@Folio+' generated successfully' as Descripcion

end 
else 

begin 

if @Del=1
begin 
Delete from Invoice_ws where id =@Id
Select 1 as Exito, 'Invoice deleted successfully' as Descripcion
end 

else 
begin 
if @Pagada = 1 
begin 
 update Invoice_ws set 
				Pagada =1,	
				Fecha_Pago = getdate()
				where Id =@Id ;
				Select 1 as Exito, 'Invoice paid successfully' as Descripcion

end 
else if @Cancelada = 1
begin 

				 update Invoice_ws set 
				Cancelada =1,
				UserCancela=@User,		
				Fecha_Cancela = getdate(),
				MotivoCancelada = @MotivoCancelada
				where Id =@Id ;
				Select 1 as Exito, 'Invoice Canceled  successfully' as Descripcion
end 
else 
begin 

if @Sel = 1	
begin
select * from Invoice_ws where id = @Id
end
else 
begin
				 update Invoice_ws set 
				Total =@Total,
				user_update=@User,		
				Date_update = getdate()
				where Id =@Id ;
				Select 1 as Exito, 'Invoice Updated  successfully' as Descripcion
end
end 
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
GRANT EXEC ON SP_UI_Factura TO Public;
GO