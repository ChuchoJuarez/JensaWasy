IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_I_Llegada' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_I_Llegada;
END
GO
CREATE PROCEDURE SP_I_Llegada
(
@NumOperacion as varchar(15),
@Caja as varchar(10),
@TipoVehiculo as int,			
@Linea as int,
@Nombre_Chofer as varchar(80),
@Pallets as int,
@Dock as varchar(35),
@EsDirecto as int,
@EsVacio as int,
@PatioId as int,
@Telefono_Chofer as varchar(50),
@Licencia_chofer as varchar(50),
@PlacasTruck as varchar(20),
@UmCPallet as int,
@PlacasCaja as varchar(12),
@Motivo as int,
@NumTruck as varchar(12),
@Sello as varchar(50),
@LlegadaID as int = 0,
@Del as int = 0,
@Asigno as int
)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  

IF @LlegadaID = 0
begin 

DECLARE @ID BIGINT
		Insert into Llegadas_registro (
				[NumOperacion],
				[NumVehiculo],
				[TipoVehiculo],			
				[Linea],
				[Nombre_Chofer],
				[Pallets],
				[Dock],
				[EsDirecto],
				[PatioId],
				[Telefono_Chofer],
				[Licencia_chofer],
				[UmCPallet],
				[Vacia],
				[PlacasTrck],
				PlacasCaja,
				Motivo,
				NumTruck, 
				sello, 
				Asigno
				)
				values (
				@NumOperacion ,
				@Caja ,
				@TipoVehiculo ,			
				@Linea ,
				@Nombre_Chofer ,
				@Pallets ,
				@Dock ,
				@EsDirecto ,
				@PatioId ,
				@Telefono_Chofer ,
				@Licencia_chofer ,
				@UmCPallet ,
				@EsVacio,
				@PlacasTruck,
				@PlacasCaja,
				@Motivo,
				@NumTruck,
				@Sello,
				@Asigno
				)
				SELECT @ID = SCOPE_IDENTITY()				
				Select 1 as Exito,convert(varchar(10),@ID)+ '-Register is successfully-'+@NumOperacion as Descripcion


end 
else 
begin 

if @Del =1
begin 
delete from Llegadas_registro where id  = @LlegadaID
Select 1 as Exito,convert(varchar(10),@LlegadaID)+ '-Deleted is successfully' as Descripcion
end 
else 

begin 
DECLARE @PuertaActual varchar(5) 

select @PuertaActual = [Dock] from Llegadas_registro where id = @LlegadaID

UPDATE Llegadas_registro Set 
				[NumVehiculo] = @Caja,
				[TipoVehiculo] = @TipoVehiculo,			
				[Linea] = @Linea,
				[Nombre_Chofer] = @Nombre_Chofer,
				[Pallets] = @Pallets,
				[Dock] = @Dock,
				[EsDirecto] = @EsDirecto,
				[PatioId] = @PatioId,
				[Telefono_Chofer] = @Telefono_Chofer,
				[Licencia_chofer]= @Licencia_chofer,
				[UmCPallet] = @UmCPallet,
				[Vacia]= @EsVacio,
				[PlacasTrck] =@PlacasTruck,
				PlacasCaja = @PlacasCaja,
				Motivo= @Motivo,
				NumTruck = @NumTruck, 
				sello = @Sello,
				asigno = @Asigno
				where id = @LlegadaID
				update [Patio_anden] set ocupado = 0 where id = @PuertaActual
				update [Patio_anden] set ocupado = 1 where id = @Dock
				Select 1 as Exito,convert(varchar(10),@LlegadaID)+ '-Updated is successfully-'+@NumOperacion as Descripcion
end

end

END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
END CATCH;   

END
GO
GRANT EXEC ON SP_I_Llegada TO Public;
GO