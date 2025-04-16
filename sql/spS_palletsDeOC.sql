IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spS_palletsDeOC' AND type = 'P')
BEGIN
	DROP PROCEDURE spS_palletsDeOC;
END
GO
CREATE PROCEDURE spS_palletsDeOC
(
	@ControlS varchar(35) =''
)
WITH ENCRYPTION
AS
BEGIN	
DECLARE @DIRECTO BIT = (SELECT DIRECTO FROM Salidas WHERE NO_CONTROL=@ControlS)

IF @DIRECTO=1 BEGIN

DECLARE @BODEGA INT=(SELECT TOP 1 BODEGA FROM inventarioDesalida WHERE no_controls=@ControlS)

		select distinct		
		p.no_pallet,  CONVERT(varchar(25),p.DATE_ADD,120) as 'Pallet_Date', isnull(i.Bodega,@BODEGA) as Bodega		
		from Pallets p
		left join inventarioDesalida i on i.no_pallet=p.no_pallet
		where p.No_ControlS=@ControlS order by p.no_pallet

END ELSE BEGIN
		select distinct
		p.no_pallet, 
		CONVERT(varchar(25),p.DATE_ADD,120) as 'Pallet_Date',i.bodega
		from  inventarioDesalida i
		left join Pallets p  on i.no_pallet = p.no_pallet
		where i.no_controls = @ControlS
		order by p.no_pallet
		END
		END
GO
GRANT EXEC ON spS_palletsDeOC TO Public;
GO