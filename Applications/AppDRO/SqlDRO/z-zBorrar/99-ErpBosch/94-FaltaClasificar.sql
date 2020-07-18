select a.DosageID,b.Name,a.ProductID,a.Name,a.Detail
from pro.Products a
left outer join alf.DosageForms b on a.DosageID=b.DosageID
where b.Active=0 
	--and a.DosageID=1 and UPPER(detail) like '%A.X%' 
	--and a.DosageID not in (3)
	--and UPPER(detail) like '%COMP%'
	--and UPPER(detail) like '%FCO%' and (UPPER(detail) like '%JGA%' OR UPPER(detail) like '%A.X') 
order by b.Name,a.Name