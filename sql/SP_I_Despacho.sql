IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_I_Despacho' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_I_Despacho;
END
GO
CREATE PROCEDURE SP_I_Despacho
(
@GatePass as varchar(15), 
@Caja as varchar(10),
@NumTruck as varchar(12),
@Motivo as int,			
@Linea as int,
@TipoCaja as int,
@Oc as varchar(15),
@User_Add as int,
@vacia as int,
@PlacasTruck as varchar(20),
@Placascaja as varchar(20),
@Sello as varchar(12),
@NoSalida as varchar(18)

)
WITH ENCRYPTION
AS
BEGIN
  
BEGIN TRY  
DECLARE @ID BIGINT
		Insert into Llegadas_registro_despacho (
				PassId,
				Motivo,
				[Linea],			
				TipoCaja,
				Oc,
				User_Add,
				Caja,
				Placa_caja,
				Truck,
				Placa_truck,
				Sello,
				vacia,
				PassOut
				)
				values (
				@GatePass ,
				@Motivo ,
				@Linea ,			
				@TipoCaja ,
				@Oc ,
				@User_Add ,
				@Caja ,
				@Placascaja ,
				@NumTruck ,
				@PlacasTruck ,
				@Sello ,
				@Vacia ,
				@NoSalida
				)
				SELECT @ID = SCOPE_IDENTITY()
				UPDATE Llegadas_registro set Fecha_salida= getdate(), salio=1, salida = @ID where NumOperacion = @GatePass
				if len(TRIM(@Caja)) > 0
				begin 
				 update [Patio_anden] set ocupado = 0 where id = (select dock from Llegadas_registro where NumOperacion = @GatePass and isnull(salio,0)=0)
				end 
				if len(TRIM(@Oc)) > 0
				begin 
				  update OrdenesDeCarga set fecha_salida_real = getdate(), despachada=1 where Folio = @Oc
				end
				Select 1 as Exito,convert(varchar(10),@ID)+ '-Out is successfully' as Descripcion
COMMIT TRANSACTION 
END TRY  
BEGIN CATCH  
   Select 0 as Exito, ERROR_MESSAGE() as Descripcion
   	ROLLBACK TRANSACTION;
END CATCH;   

END
GO
GRANT EXEC ON SP_I_Despacho TO Public;
GO