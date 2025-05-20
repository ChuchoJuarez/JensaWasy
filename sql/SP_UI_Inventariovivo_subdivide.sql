IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SP_UI_Inventariovivo_subdivide' AND type = 'P')
BEGIN
    DROP PROCEDURE SP_UI_Inventariovivo_subdivide;
END
GO
CREATE PROCEDURE SP_UI_Inventariovivo_subdivide
(
    @cantidadsubidivision FLOAT = 0,
    @ID INT = 0,
    @bodega INT = 0,
    @usuario INT = 0
)
WITH ENCRYPTION
AS
BEGIN
    DECLARE @ID_hijo INT;
    
    -- Validación básica
    IF @cantidadsubidivision <= 0
    BEGIN
        RAISERROR('La cantidad de subdivisión no es válida', 16, 1);
        RETURN;
    END
    
    BEGIN TRANSACTION;
    BEGIN TRY
               -- 1. Copiar el registro padre completo al hijo
       INSERT INTO inventariovivo (
      [no_control]
      ,[bodega]
      ,[serie]
      ,[no_parte]
      ,[descripcion]
      ,[numero_referencia]
      ,[cantidad]
      ,[cantidad_disponible]
      ,[unidad]
      ,[peso]
      ,[seccion]
      ,[no_controlS]
      ,[cantidad_salida]
      ,[USER_ADD]
      ,[DATE_ADD]
      ,[USER_UPDATE]
      ,[DATE_UPDATE]
      ,[no_pallet]
      ,[no_parte_c]
      ,[rma]
      ,[Packlist]
      ,[Cliente]
      ,[unidad_bulto]
      ,[Damage]
      ,[HAZMAT]
      ,[STATUS]
      ,[EXPIRATIONDATE]
      ,[cantidad_retencion]
      ,[codigo_retencion]
      ,[lote_tarima]
      ,[temperature]
      ,[lote_cliente]
      ,[CANTIDAD_RENTENCION]
      ,[LOTE]
      ,[HAZMAT_CODE]
      ,[ParteId]
      ,[rack],
            cantidad_bulto, Cantidad_bulto_original,
            User_Subdivision, Fecha_subdivision, Subdivision
        )
        SELECT 
       [no_control]
      ,[bodega]
      ,[serie]
      ,[no_parte]
      ,[descripcion]
      ,[numero_referencia]
      ,1
      ,1
      ,[unidad]
      ,[peso]
      ,[seccion]
      ,[no_controlS]
      ,[cantidad_salida]
      ,[USER_ADD]
      ,[DATE_ADD]
      ,[USER_UPDATE]
      ,[DATE_UPDATE]
      ,[no_pallet]
      ,[no_parte_c]
      ,[rma]
      ,[Packlist]
      ,[Cliente]
      ,[unidad_bulto]
      ,[Damage]
      ,[HAZMAT]
      ,[STATUS]
      ,[EXPIRATIONDATE]
      ,[cantidad_retencion]
      ,[codigo_retencion]
      ,[lote_tarima]
      ,[temperature]
      ,[lote_cliente]
      ,[CANTIDAD_RENTENCION]
      ,[LOTE]
      ,[HAZMAT_CODE]
      ,[ParteId]
      ,[rack],
            (cantidad_bulto - @cantidadsubidivision), 
            (cantidad_bulto - @cantidadsubidivision),
            @usuario, GETDATE(), ISNULL(Subdivision, 0) + 1
        FROM inventariovivo 
        WHERE id = @ID;
        
        SET @ID_hijo = SCOPE_IDENTITY();
        
        UPDATE inventariovivo SET 
            cantidad_bulto = @cantidadsubidivision,
            User_Update = @usuario,
            Date_Update = GETDATE(),
            ID_Sub = @ID_hijo
        WHERE ID = @ID;
        Select 1 as Exito, 'The subvision has been created successfully' as Descripcion
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
         Select 0 as Exito, ERROR_MESSAGE() as Descripcion
    END CATCH
END
GO
GRANT EXEC ON SP_UI_Inventariovivo_subdivide TO Public;
GO