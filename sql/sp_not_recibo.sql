IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_not_recibo' AND type = 'P')
BEGIN
    DROP PROCEDURE sp_not_recibo;
END
GO
CREATE PROCEDURE sp_not_recibo
(
    @control VARCHAR(25)='',
    @bodega INT = 0
)
WITH ENCRYPTION
AS
BEGIN
    DECLARE @SUBJECT VARCHAR(MAX) = 'Arrival Control Notice || ' + @control 

    DECLARE @DATAGENERAL VARCHAR(MAX)

    SET @DATAGENERAL = (
    SELECT 
    '<table> '+
    '<tr><td colspan=''3'' class="table-title">You are notified that 
The following merchandise has been received</td></tr> '+
    '<tr><td colspan=''3''>Customer: &nbsp; '+ISNULL(CONVERT(VARCHAR,C.Nom),'')+' </td></tr> '+
    '<tr><td colspan=''2''>Control No: &nbsp; '+ISNULL(CONVERT(VARCHAR,E.control),'')+' </td> '+
    '<td colspan=''1''>Arrival Date: &nbsp; '+ISNULL(CONVERT(VARCHAR,fecha_llegada,111),'')+' '+ISNULL(CONVERT(VARCHAR,hora_llegada),'')+' </td></tr> '+
    '<tr><td colspan=''3''>Reference/Pedimento: &nbsp; '+ISNULL(CONVERT(VARCHAR,referencia_cliente),'')+' </td></tr> '+
    '<tr><td>Carrier: &nbsp; '+ISNULL(CONVERT(VARCHAR,L.tranombre),'')+' </td> '+
    '<td> Trailer: &nbsp; '+ISNULL(CONVERT(VARCHAR,caja),'')+' </td> '+
    '<td> Seals: &nbsp; '+ISNULL(CONVERT(VARCHAR,sellos),'')+' </td></tr> '+
    '<tr><td> BL: &nbsp; '+ISNULL(CONVERT(VARCHAR,bl),'')+' </td> '+
    '<td> Invoice: &nbsp; '+ISNULL(CONVERT(VARCHAR,factura),'')+' </td> '+
    '<td> Order No: &nbsp; '+ISNULL(CONVERT(VARCHAR,numero_orden),'')+' </td></tr> '+
    '<tr><td colspan=''3''> Total Pallets/Bundles: &nbsp; '+ISNULL(CONVERT(VARCHAR,total_tarimas2),'')+' </td></tr></table> '
    FROM Entrada E
    LEFT JOIN Cliente C ON C.id=E.cliente
    LEFT JOIN Transfer L ON L.traClave = E.linea
    WHERE e.control=@control AND bodegaId=@bodega
    )

    DECLARE @DETALLE VARCHAR(MAX)

    SET @DETALLE =
    (
        SELECT STUFF((
            SELECT 
                '<table>' +
                    '<tr class="header-row"><td colspan="9">Packlist: ' + Packlist + '</td></tr>' + 
                    '<thead>' + 
                        '<tr>' +
                            '<th>Serial Number</th>' +
                            '<th>Part</th>' +
                            '<th>Description</th>' +
                            '<th>Reference Number</th>' +
                            '<th>Quantity</th>' +
                            '<th>Unit</th>' +
                            '<th>Weight</th>' +
                            '<th>Section</th>' +
                            '<th>RMA</th>' +
                        '</tr>' +
                    '</thead>' +
                    '<tbody>' +
                        ISNULL((
                            SELECT STUFF((
                                SELECT 
                                    '<tr>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.serie), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.no_parte), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.descripcion), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.numero_referencia), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.cantidad), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, U.descripcion), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.peso), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, S.descripcion), '') + '</td>' +
                                        '<td>' + ISNULL(CONVERT(VARCHAR, I.rma), '') + '</td>' +
                                    '</tr>'
                                FROM inventariovivo I
                                LEFT JOIN SeccionesBodega S ON S.ID = I.seccion
                                LEFT JOIN cto_unidad U ON U.ID = I.unidad
                                WHERE I.no_control = @control 
                                  AND I.bodega = @bodega 
                                  AND I.PACKLIST = P.Packlist
                                FOR XML PATH(''), TYPE).value('.', 'VARCHAR(MAX)')
                            , 1, 0, '')
                        ), '') +
                    '</tbody>' +
                '</table>'
            FROM Entrada_Packlist P 
            WHERE ENTRADA = @control
            FOR XML PATH(''), TYPE).value('.', 'VARCHAR(MAX)')
        , 1, 0, '')
    );	

    SELECT @DATAGENERAL [DATAGENERAL], @DETALLE [DETALLE], @SUBJECT AS [SUBJECT]
END
GO
GRANT EXEC ON sp_not_recibo TO Public;
GO