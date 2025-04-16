IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spi_bitacora_movimientos' AND type = 'P')
BEGIN
	DROP PROCEDURE spi_bitacora_movimientos;
END
GO
CREATE PROCEDURE spi_bitacora_movimientos
(
@Control VARCHAR(25) = '',
@Modulo VARCHAR(20)='',
@Modificacion VARCHAR(10)='', 
@Usuario_id int=0,
@Notas varchar(200)=''

)
WITH ENCRYPTION
AS
BEGIN

INSERT INTO Jensa_BITACORA (Control, Modulo,Modificacion, Usuario_id, Fecha, Notas)
VALUES(@Control, @Modulo, @Modificacion, @Usuario_id, GETDATE(),@Notas)

END
GO
GRANT EXEC ON spi_bitacora_movimientos TO Public;
GO