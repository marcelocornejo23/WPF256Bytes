select * from pro.vproddrugs where drugid=20 and dosageid=201 and munitid=3 and POWER='70'
select * from pro.vprodlaboratories where drugid=20 and dosageid=201 and munitid=3 and POWER='70'
order by name 
select ProductID,a.Name,Detail,Units,b.Name,PPrice,PPriceDate
from pro.Products  a
left outer join alf.Laboratories b on a.LaboratoryID=b.LaboratoryID
where drugid=20 and dosageid=201 and munitid=3 and POWER='70'
order by a.Name,Detail