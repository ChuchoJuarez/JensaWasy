IF EXISTS (SELECT name FROM sysobjects WHERE name = 'sp_Pallets' AND type = 'P')
BEGIN
	DROP PROCEDURE sp_Pallets;
END
GO
CREATE PROCEDURE sp_Pallets
(
@opcion VARCHAR(20) = '' --N: New Pallet, O: Open Pallet, C: Close Pallet
,@noPallet VARCHAR(25) = ''
,@usuario INT
,@TipoBulto Int=0
,@Bodega int=NULL
)
WITH ENCRYPTION
AS
BEGIN
	IF @opcion  = 'N'
	BEGIN
		DECLARE @CEROS  varchar(6) = '0000'
		DECLARE @Year VARCHAR(4)= CAST(YEAR(GETDATE()) AS VARCHAR)
		DECLARE @CONSECUTIVO INT = (SELECT ISNULL(MAX(ID),0) + 1 FROM pallets (NOLOCK))
		DECLARE @pallet VARCHAR(50) = @Year + RIGHT(@Ceros + CAST(@CONSECUTIVO AS VARCHAR), 5) --+ '/' + @Year

		if (len(trim(@noPallet)) > 0)
		begin 
		set @pallet = @noPallet
		end


		UPDATE Pallets set fecha_cierre = GETDATE(), user_update = @usuario, date_update = GETDATE()
		WHERE no_pallet = @noPallet

		INSERT INTO pallets(no_pallet, user_add, date_add,bodega, TipoBulto)
		VALUES (@pallet, @usuario, GETDATE(),@Bodega, @TipoBulto)



		SELECT @pallet as NOPALLET
	END
	ELSE
	BEGIN
		IF @opcion  = 'O'
		BEGIN
			UPDATE Pallets set fecha_cierre = NULL, user_update = @usuario, date_update = GETDATE()
			WHERE no_pallet = @noPallet
		END
		ELSE
		BEGIN 
			IF @opcion  = 'C'
			BEGIN
				UPDATE Pallets set fecha_cierre = GETDATE(), user_update = @usuario, date_update = GETDATE(),TipoBulto=@TipoBulto
				WHERE no_pallet = @noPallet
			END
		END
	END


  END
GO
GRANT EXEC ON sp_Pallets TO Public;
GO