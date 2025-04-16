IF EXISTS (SELECT name FROM sysobjects WHERE name = 'SPS_RobotDocRecibidos' AND type = 'P')
BEGIN
	DROP PROCEDURE SPS_RobotDocRecibidos;
END
GO
CREATE PROCEDURE SPS_RobotDocRecibidos
(
 @FechaF as varchar(10),
 @FechaT as varchar(10)
)
WITH ENCRYPTION
AS
BEGIN

select em.EntryNo as 'ENTRY',
count(distinct d7533.id) as '7533',  
count(distinct d7501.id) as '7501',  
count(distinct dinv.id) as 'INV',  
count(distinct doc.id) as 'PREF', 
count(distinct doc2.id) as 'CUSTOM',
count(distinct doc3.id) as 'TOTALES'
from Embarques em
left join Documentos d7533 on em.EntryNo =d7533.DocId and d7533.FormCode = 'RBS_7533'
left join Documentos d7501 on em.EntryNo =d7501.DocId and d7501.FormCode = 'CBP20'
left join Documentos dinv on em.EntryNo =dinv.DocId and dinv.FormCode = 'RBS_INV'
left join Documentos doc on em.EntryNo =doc.DocId 
and doc.FormCode like 'RBS%' and doc.FormCode not in  ('RBS_7533', 'CBP20', 'RBS_INV')
left join Documentos doc2 on em.EntryNo =doc2.DocId 
and doc2.FormCode like 'CBP%' and doc2.FormCode not in  ('RBS_7533', 'CBP20', 'RBS_INV')
left join Documentos doc3 on em.EntryNo =doc3.DocId 
where em.PeticionID in(
select id from Peticion p where CONVERT(date, p.DateRec) = convert(date, getdate())) 
or 
em.PeticionID1 in(select id from Peticion p where CONVERT(date, p.DateRec) = convert(date, getdate()))
group by em.EntryNo


END
GO
GRANT EXEC ON SPS_RobotDocRecibidos TO Public;
GO