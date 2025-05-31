IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SpiU_ChargesWms' AND type = 'P')
	DROP PROCEDURE SpiU_ChargesWms
GO
CREATE PROCEDURE SpiU_ChargesWms
(
    @ID int,
	@Control as varchar(50),
    @Concepto as int,	
	@Cantidad as int,	
	@Para as varchar(50),	
	@Responsable as int,
	@Bodega as int,
	@Mpg as varchar(50),
	@Delete as int,
	@UserID as int,
	@Referencia as varchar(20)='',
	@ClienteID int=0,
	@FacturaID int =0
)									
WITH ENCRYPTION
AS
BEGIN
if @ID = 0
begin
			INSERT INTO CargosDeBodega
			(
				Control,
				Referencia,
				Concepto,
				Cantidad,
				Para,
				Responsable,
				Mpg,
				Bodega,
				User_ADD,
				ClienteID,
				Activo
			)
			VALUES  
			( 
				@Control,
				@Referencia,
				@Concepto,
				@Cantidad,
				@Para,
				@Responsable,
				@Mpg,
				@Bodega,
				@UserID,
				@ClienteID,
				1
			);
end 
else
begin 

if @Delete = 1
begin 
delete from CargosDeBodega where Id = @ID;
end 
else 
begin 

if @FacturaId= 0
begin
UPDATE CargosDeBodega SET
			Cantidad = @Cantidad,
		    Para = @Para,
			Responsable = @Responsable,
			Mpg = @Mpg,	
			Date_Update = GETDATE(),
			User_Update =  @UserID
			where Id = @ID		
end 
else 
begin 
UPDATE CargosDeBodega SET
			FacturaID = @FacturaID,	
			Date_Update = GETDATE(),
			User_Update =  @UserID
			where Id = @ID		
end 			
end 


end	
END
GO


