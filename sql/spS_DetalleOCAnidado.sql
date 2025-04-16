IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_DetalleOCAnidado' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_DetalleOCAnidado;
END
GO
CREATE PROCEDURE spS_DetalleOCAnidado
(
	@OCID int = 0
)
WITH ENCRYPTION
AS
BEGIN	

			select  distinct
		'' as '<span class="fas fa-eye"><span>',
		S.id as IDS,
			S.no_control 'Control', 
			convert(varchar(25),S.DATE_ADD,120) as 'Date',
			Co.Nombre as 'Consignee',
			isnull(Co.Direccion,'')+', '+
			isnull(Co.SectorCol,'')+', '+
			isnull(Co.Cd,'')+', '+
			isnull(Co.Edo,'')+', '+
			isnull(Co.CP,'')+', '+
			isnull(Co.Pais,'') as 'Destination',S.PO,
			Oc.bodega,	
			S.ReferenciaS,
			S.Cliente
			FROM inventarioDesalida I 
			LEFT JOIN Pallets P ON I.no_pallet=P.no_pallet 
			LEFT JOIN OrdenesDeCarga OC ON P.ORDEN_CARGA=OC.ID
			LEFT JOIN Salidas S ON S.no_control=I.no_controls
			LEFT JOIN ConsignatariosBodega CO ON CO.ID = S.Consignatario
			WHERE OC.ID=@OCID	

END
GO
GRANT EXEC ON spS_DetalleOCAnidado TO Public;
GO