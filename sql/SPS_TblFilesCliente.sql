IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_TblFilesCliente' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_TblFilesCliente;
END
GO
CREATE PROCEDURE SPS_TblFilesCliente
(
@CompanyKey  as varchar(20),
@ID as int
)
WITH ENCRYPTION
AS
BEGIN
if @ID =0
begin 
select 
Fc.ID,
Fc.TipoFile ,
TFc.Descripcion as 'Type',
 convert(varchar(10), Fc.Fecha_vencimiento,101)as Expiration,
case when Fc.Fecha_up is null then 
convert(varchar(10), Fc.Fecha_reg,101) + ' '+convert(varchar(5),Fc.Fecha_reg,108) else 
convert(varchar(10), Fc.Fecha_up,101) + ' '+convert(varchar(5),Fc.Fecha_up,108)
end as 'Last Update',
case when Fc.User_up is null then 
case Fc.InternoAct when 1 then ui.Nombre else uci.Nombre end else 
case Fc.InternoAct when 1 then uu.Nombre else ucu.Nombre end  end as 'User Update',
'<button class="btn btn-sm btn-danger" onclick="DeleteFile('+convert(varchar(20),Fc.ID)+')"><span class="fas fa-trash"></span></button>' as 'Delete',
'<button class="btn btn-sm btn-primary" onclick="ShowFile('+convert(varchar(20),Fc.ID)+')"><span class="fas fa-eye"></span></button>' as 'Show'
 from FilesCliente Fc
left join Usuarios_General ui on fc.User_reg = ui.id
left join Usuarios_General uu on fc.User_Up =uu.ID
left join Usuarios_Cliente uci on fc.User_reg = uci.id
left join Usuarios_Cliente ucu on fc.User_Up =ucu.ID
left join Cto_Tipo_FileCliente TFc on Fc.TipoFile = Tfc.ID
where Fc.KeyCLiente = @CompanyKey
end 
else 
begin 
Select [Base64] from FilesCliente where id  = @ID
end 

END
GO
GRANT EXEC ON SPS_TblFilesCliente TO Public;
GO