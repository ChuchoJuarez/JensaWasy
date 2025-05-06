IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_DataByGetPass' AND type = 'P')
BEGIN
    DROP PROCEDURE SPS_DataByGetPass;
END
GO
CREATE PROCEDURE SPS_DataByGetPass
(
    @Control as varchar(30),
    @Type as int
)
WITH ENCRYPTION
AS
BEGIN
    BEGIN TRY  
        DECLARE @RecordCount INT
        DECLARE @Salio BIT

        IF @Type = 1
        BEGIN 
            -- Verificar si existe el registro y si ya salió
            SELECT @Salio = ISNULL(salio, 0) 
            FROM Llegadas_registro 
            WHERE NumOperacion = @Control
            
            SET @RecordCount = @@ROWCOUNT
            
            IF @RecordCount = 0
                SELECT 0 as Exito, 'No data' as Descripcion
            ELSE IF @Salio = 1
                SELECT 0 as Exito, 'El gate pass ya dio salida, no es posible usarlo nuevamente' as Descripcion
            ELSE
                SELECT * from Llegadas_registro where NumOperacion = @Control and isnull(salio,0) = 0
        END 
        ELSE IF @Type = 2
        BEGIN
            -- Asumí que el tipo 2 debería tener una lógica similar al tipo 1
            SELECT @Salio = ISNULL(salio, 0) 
            FROM Llegadas_registro 
            WHERE NumOperacion = @Control
            
            SET @RecordCount = @@ROWCOUNT
            
            IF @RecordCount = 0
                SELECT 0 as Exito, 'No data' as Descripcion
            ELSE IF @Salio = 1
                SELECT 0 as Exito, 'The gate pass has already been issued, it is not possible to use it again.' as Descripcion
            ELSE
                -- Aquí deberías poner la lógica específica para el tipo 2
                -- Como no estaba en el original, dejo este placeholder
                SELECT 0 as Exito, 'Función no implementada para Type 2' as Descripcion
        END
        ELSE IF @Type = 3
        BEGIN 
            SELECT @RecordCount = COUNT(*) 
            FROM Llegadas_registro 
            WHERE id = CONVERT(int, @Control) AND ISNULL(salio,0) = 0
            
            IF @RecordCount = 0
                SELECT 0 as Exito, 'No data' as Descripcion
            ELSE
                SELECT * from Llegadas_registro where id = CONVERT(int, @Control) AND ISNULL(salio,0) = 0
        END 
        ELSE IF @Type = 11
        BEGIN 
            SELECT @RecordCount = COUNT(*) 
            FROM Llegadas_registro 
            WHERE NumOperacion = @Control
            
            IF @RecordCount = 0
                SELECT 0 as Exito, 'No data' as Descripcion
            ELSE
                SELECT * from Llegadas_registro where NumOperacion = @Control 
        END 
        ELSE IF @Type = 4
        BEGIN 
            SELECT @RecordCount = COUNT(*) 
            FROM [dbo].[llegadas_files] 
            WHERE llegadaid = CONVERT(int, @Control)
            
            IF @RecordCount = 0
                SELECT 0 as Exito, 'No data' as Descripcion
            ELSE
                SELECT 
                    lr.Id as 'ID',
                    lr.LlegadaId as 'GateID',
                    lr.FilenameDoc,
                    lr.[Base64] as B64,
                    td.Descripcion as 'Type',
                    lr.TipoFile
                FROM [dbo].[llegadas_files] lr
                LEFT JOIN [cto_tipo_filespass] td ON lr.TipoFile = td.id
                WHERE lr.llegadaid = CONVERT(int, @Control)
        END 
        ELSE 
        BEGIN 
            SELECT @RecordCount = COUNT(*) 
            FROM Llegadas_guias_registro 
            WHERE Id_Registro = CONVERT(int, @Control)
            
            IF @RecordCount = 0
                SELECT 0 as Exito, 'No data' as Descripcion
            ELSE
                SELECT * FROM Llegadas_guias_registro WHERE Id_Registro = CONVERT(int, @Control)
        END 
    END TRY  
    BEGIN CATCH  
        SELECT 0 as Exito, ERROR_MESSAGE() as Descripcion
        ROLLBACK TRANSACTION;
    END CATCH;   
END
GO
GRANT EXEC ON SPS_DataByGetPass TO Public;
GO