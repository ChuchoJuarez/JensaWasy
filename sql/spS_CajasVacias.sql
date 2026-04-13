IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_CajasVacias' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_CajasVacias;
END
GO
CREATE PROCEDURE spS_CajasVacias
(
	@RegID  as  int
)
WITH ENCRYPTION
AS
BEGIN	

IF @RegID > 0 
BEGIN

select * from Llegadas_registro where id = @RegID
END 

ELSE
BEGIN
select * from Llegadas_registro where Vacia = 1
END

END
GO
GRANT EXEC ON spS_CajasVacias TO Public;
