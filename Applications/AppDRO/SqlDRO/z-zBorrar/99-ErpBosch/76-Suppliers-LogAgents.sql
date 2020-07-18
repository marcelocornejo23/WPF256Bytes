Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=10002
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=104
GO	

-- gln repetidos
select SupplierID,Name,Cuit,GLN,Active,Address
from ERPBosch.Purchasing.Suppliers
where gln in (Select gln from ERPBosch.Purchasing.Suppliers where GLN<>'' group by GLN having COUNT(gln)>1)
order by gln

Update ERPBosch.Purchasing.Suppliers 
	Set Gln=''
	From ERPBosch.Purchasing.Suppliers
	Where supplierid in (10013,405,79,411,345,262,299,233,234,236,240,319,334,413,805,810,8013,388)
		or gln='1111111111111'
GO
Update ERPBosch.Purchasing.Suppliers 
	Set GLN=z.Gln
	From ERPBosch.Purchasing.Suppliers y,
	(Select e.SupplierID,GLN=c.gln_origen
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.Suppliers b On a.LogAgentID=b.SupplierID
		Left Outer Join MTSBosch.Trace.AnmatTransc c On c.Doc='IC' 
			and a.DocID=c.DocID and c.ErrMsg=''
		Left Outer Join ERPBosch.Purchasing.Suppliers d On d.GLN=c.gln_origen	
		Left Outer Join ERPBosch.Purchasing.Suppliers e On c.cuit_origen=e.Cuit and e.GLN=''
		Where b.GLN<>c.gln_origen and d.SupplierID is null) z
	Where y.SupplierID=z.SupplierID
GO
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=z.LogAgentID
	From ERPBosch.Purchasing.Receivings y,
	(Select a.DocID,LogAgentID=y.SupplierID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join MTSBosch.Trace.AnmatTransc z On a.DocID=z.DocID and z.Doc='IC' and z.ErrMsg=''
		Left Outer Join ERPBosch.Purchasing.Suppliers y On z.gln_origen=y.GLN and y.Active=1
		Where z.DocID is not null and y.SupplierID is not null
		Group By a.DocID,y.SupplierID) z
	Where y.DocID=z.DocID
GO
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=z.LogAgentID
	From ERPBosch.Purchasing.Receivings y,
	(Select a.DocID,LogAgentID=d.SupplierID
		From ERPBosch.Purchasing.Receivings a
		Left Outer Join ERPBosch.Purchasing.Suppliers b On a.LogAgentID=b.SupplierID
		Left Outer Join MTSBosch.Trace.AnmatTransc c On c.Doc='IC' 
			and a.DocID=c.DocID and c.ErrMsg=''
		Left Outer Join ERPBosch.Purchasing.Suppliers d On d.GLN=c.gln_origen	
		Where b.GLN<>c.gln_origen 
			and d.SupplierID is not null) z
	Where y.DocID=z.DocID
GO

Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=8014
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=334
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=10004
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=805
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=801
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=388
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=10008
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=411
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=444
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=437
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=10012
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=133
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=443
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=333
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=128
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=809
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=8014
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=240
Update ERPBosch.Purchasing.Receivings
	Set LogAgentID=10007
	From ERPBosch.Purchasing.Receivings
	Where LogAgentID=319
Update ERPBosch.Purchasing.Suppliers 
	Set Name='ROFINA S.A.I.C.F.'
	From ERPBosch.Purchasing.Suppliers
	Where SupplierID=8014
GO

-- Comprobacion, Los agentes logisticos asignados a los ingresos deben tener 
-- el mismo gln que el aprobado en la transmision de trazabilidad
Select c.cuit_origen,c.gln_origen,e.SupplierID,e.Name,e.Cuit
From ERPBosch.Purchasing.Receivings a
Left Outer Join ERPBosch.Purchasing.Suppliers b On a.LogAgentID=b.SupplierID
Left Outer Join MTSBosch.Trace.AnmatTransc c On c.Doc='IC' 
	and a.DocID=c.DocID and c.ErrMsg=''
Left Outer Join ERPBosch.Purchasing.Suppliers d On d.GLN=c.gln_origen	
Left Outer Join ERPBosch.Purchasing.Suppliers e On c.cuit_origen=e.Cuit and e.GLN=''
Where b.GLN<>c.gln_origen 
Group by c.cuit_origen,c.gln_origen,e.SupplierID,e.Name,e.Cuit	
