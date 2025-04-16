IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_EscenosOc' AND type = 'P')
BEGIN
	DROP PROCEDURE SP_UI_EscenosOc;
END
GO
CREATE PROCEDURE SP_UI_EscenosOc
(
	@OCID int = 0,
	@ConsecutivePalletFlag bit = 0
)
WITH ENCRYPTION
AS
BEGIN

	IF @ConsecutivePalletFlag = 0
		begin
		
			select 
			p.no_pallet as Pallet, 
			CONVERT(varchar(25),p.DATE_ADD,120) as 'Pallet Date',
			(CASE WHEN Escaneado = 1 THEN 1 ELSE '' END) as Scanned
			from [dbo].Pallets p
			where p.Orden_carga = @OCID
			order by p.id

		end
	else
		begin

			select 
			p.no_pallet as Pallet, 
			CONVERT(varchar(25),p.DATE_ADD,120) as 'Pallet Date',
			(CASE WHEN Escaneado = 1 THEN 1 ELSE '' END) as Scanned
			from [dbo].Pallets p
			where p.Orden_carga = @OCID
			order by p.id
		end
  END
GO
GRANT EXEC ON SP_UI_EscenosOc TO Public;
GO