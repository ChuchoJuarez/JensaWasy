IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spUI_OrdenDeCarga' AND type = 'P')
BEGIN
	DROP PROCEDURE spUI_OrdenDeCarga;
END
GO
CREATE PROCEDURE spUI_OrdenDeCarga
(
	@Pallet varchar(35) = ''
	,@ControlS varchar(30)=''
    ,@Carrier int = 0
	,@Caja varchar(25) = ''	
	,@Cliente int = 0
	,@User int = 0	
	,@Cierre int = 0
	,@OCID int = 0	
	,@bodega INT =0
	,@Edirecta INT =0
	,@Result as int=0 out
	,@ResultMsj as varchar(max) = '' out
)
WITH ENCRYPTION
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION;
Declare @NotasComentarios varchar(200)
DECLARE @FOLIO VARCHAR(25) = (SELECT FOLIO FROM OrdenesDeCarga WHERE ID=@OCID)
	if @Cierre =1
	begin 
		Update OrdenesDeCarga set Fecha_Cierre = GETDATE(), UserCierra = @User, Activa=0 where ID = @OCID;
		Update Salidas set Finalizada =1, Fecha_fin= GETDATE(), date_end_validateSNI = GETDATE() where OC = @FOLIO
		 
		 SET @NotasComentarios = ' Departure Completed ' + CONVERT(VARCHAR,@FOLIO)

		 EXEC spi_bitacora_movimientos @Control=@FOLIO, @Modulo='Departure Scan', @Modificacion='Update', @Usuario_id=@User, 
		@Notas=@NotasComentarios

	end
	else
	begin
		Declare @OC2 as varchar(50);
		Declare @OC_ID2 as int;
		DECLARE @noControl2 VARCHAR(25) = ''
			DECLARE @PREFIJO2 VARCHAR(5) = (SELECT  ISNULL(prefijoC,'') FROM BODEGAS WHERE ID = @bodega)
			DECLARE @YEAR2 VARCHAR(4) = SUBSTRING(CONVERT(VARCHAR(4),YEAR(GETDATE())),3,2)
			DECLARE @CEROS2 VARCHAR(8) = '0000'
			DECLARE @CONSECUTIVO2 INT = (SELECT ISNULL(OCs,0) + 1 FROM BODEGAS WHERE ID = @bodega)
			DECLARE @CONSECUTIVO_STR2 VARCHAR(10) = RIGHT(@Ceros2 + CAST(@Consecutivo2 as varchar),7)			
			SET @noControl2 = @PREFijo2 + @Consecutivo_str2 + '/' + CONVERT(VARCHAR(2),@Year2)

			INSERT INTO OrdenesDeCarga(Folio,Carrier,Caja,UserAdd,Cliente,Bodega)VALUES(@noControl2,@Carrier,@Caja,@User,@Cliente,@bodega);
			SET @OC_ID2 = SCOPE_IDENTITY();
			SET @OC2 = (SELECT Folio FROM OrdenesDeCarga WHERE ID=@OC_ID2);
			UPDATE BODEGAS SET OCs = @CONSECUTIVO2 WHERE ID = @bodega
			/*UPDATE Pallets set Orden_carga =@OC_ID2 where no_pallet=@Pallet
			UPDATE Salidas set OC =@OC2  where no_control = @ControlS*/
			UPDATE Pallets set Orden_carga =@OC_ID2 where NO_CONTROLS in ( SELECT value FROM (
					SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS rn,
					LTRIM(RTRIM(m.n.value('.[1]', 'varchar(8000)'))) AS value
					FROM (
					SELECT CAST('<XMLRoot><RowData>' + REPLACE(@ControlS, ',', '</RowData><RowData>') + '</RowData></XMLRoot>' AS XML) AS x
					) t
					CROSS APPLY x.nodes('/XMLRoot/RowData') m(n)
														) t
	) 	
			UPDATE salidas set OC =@OC2,Caja=@Caja, linea=@Carrier where no_control in (
	SELECT value
FROM (
    SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS rn,
        LTRIM(RTRIM(m.n.value('.[1]', 'varchar(8000)'))) AS value
    FROM (
        SELECT CAST('<XMLRoot><RowData>' + REPLACE(@ControlS, ',', '</RowData><RowData>') + '</RowData></XMLRoot>' AS XML) AS x
    ) t
    CROSS APPLY x.nodes('/XMLRoot/RowData') m(n)
) t
	) 	
	if @Edirecta =1
	begin
	    Update OrdenesDeCarga set Fecha_Cierre = GETDATE(), UserCierra = @User, Activa=0 where ID = @OC_ID2;
		Update Salidas set Finalizada =1, Fecha_fin= GETDATE(), date_end_validateSNI = GETDATE() where OC = @OC2
		 
		 SET @NotasComentarios = ' Departure Completed ' + CONVERT(VARCHAR,@OC2)

		 EXEC spi_bitacora_movimientos @Control=@OC2, @Modulo='Departure Scan', @Modificacion='Update', @Usuario_id=@User, 
		@Notas=@NotasComentarios
	end

	END	

SET @Result = '1'
SET @ResultMsj ='Load order '+@OC2+' successfully created/updated';
print @OC2;
print @Pallet;
COMMIT TRANSACTION 
END TRY
BEGIN CATCH
	PRINT ERROR_MESSAGE();
	PRINT 'LINE: '+CAST(ERROR_LINE() AS VARCHAR(10));
	SET @Result = '0'
	SET @ResultMsj ='LINE: '+CAST(ERROR_LINE() AS VARCHAR(10))+' '+ERROR_MESSAGE();
ROLLBACK TRANSACTION;
END CATCH;
	
END
GO
GRANT EXEC ON spUI_OrdenDeCarga TO Public;
GO
