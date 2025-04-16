IF EXISTS (SELECT name FROM sysobjects WHERE name = 'spD_DDataLlegada' AND type = 'P')
BEGIN
	DROP PROCEDURE spD_DDataLlegada;
END
GO
CREATE PROCEDURE spD_DDataLlegada
(
   @IdLlegada int,
   @Op int

)
WITH ENCRYPTION
AS
BEGIN
if @Op = 1
begin 
Delete from [dbo].[llegadas_files] where  Llegadaid = @IdLlegada;
end 
else 
begin 
Delete from [dbo].[Llegadas_guias_registro] where  id_registro = @IdLlegada;
end 
		

END
GO
GRANT EXEC ON spD_DDataLlegada TO Public;
GO