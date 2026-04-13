IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SpiU_Transbordos' AND type = 'P')
	DROP PROCEDURE SpiU_Transbordos
GO
CREATE PROCEDURE SpiU_Transbordos
(
    @ID int,
    @EntradaID as int,	
	@Linea as int,	
	@Caja as varchar(50),	
	@Sellos as varchar(50),	
	@Comentarios as varchar(MAX),
	@Placas as varchar(50),	
	@Especial_instrucciones as varchar(MAX),
	@UserID as int,
	@Delete int =0,
	@EndTransbordo int =0,
	@CancelTransbordo int =0
)									
WITH ENCRYPTION
AS
BEGIN
if @ID = 0
begin
			INSERT INTO transbordo
			(
				Linea,
				Entradaid,
				Caja,
				Sellos,
				Comentarios,
				USER_ADD,
				Placas,
				Especial_instrucciones
			)
			VALUES  
			( 
				@Linea,
				@EntradaID,
				@Caja,
				@Sellos,
				@Comentarios,
				@UserID,
				@Placas,
				@Especial_instrucciones
			);
				 Select 1 as Exito, 'the transbord has been started successfully' as Descripcion
end 

else if @EndTransbordo = 1
begin

UPDATE transbordo SET
    Comentarios = ISNULL(comentarios, '') + 
                  CASE 
                      WHEN comentarios IS NULL OR comentarios = '' THEN @Comentarios
                      ELSE CHAR(13) + CHAR(10) + @Comentarios
                  END,
	Status=2,
    FechaFin = GETDATE(),
    UserTransbordo = @UserID
WHERE Id = @ID
 Select 1 as Exito, 'the transbord has been finished successfully' as Descripcion
end

else if @CancelTransbordo = 1
begin
UPDATE transbordo SET
			  Comentarios = ISNULL(comentarios, '') + 
                  CASE 
                      WHEN comentarios IS NULL OR comentarios = '' THEN @Comentarios
                      ELSE CHAR(13) + CHAR(10) + @Comentarios
                  END,
			FechaCancelado = GETDATE(),
			Status=3,
			USER_CANCEL =  @UserID
			where Id = @ID
			Select 1 as Exito, 'the transbord has been canceled successfully' as Descripcion
end
else
begin 

if @Delete = 1
begin 
delete from transbordo where Id = @ID;
end 
else 
begin 

UPDATE transbordo SET
			Linea = @Linea,	
			Caja = @Caja,
			Sellos = @Sellos,
		   Comentarios = ISNULL(comentarios, '') + 
                  CASE 
                      WHEN comentarios IS NULL OR comentarios = '' THEN @Comentarios
                      ELSE CHAR(13) + CHAR(10) + @Comentarios
                  END,
			Placas = @Placas,	
			Especial_instrucciones = @Especial_instrucciones,	
			Date_Update = GETDATE(),
			User_Update =  @UserID
			where Id = @ID			
			Select 1 as Exito, 'the transbord has been updated successfully' as Descripcion
end 


end	
END
GO


