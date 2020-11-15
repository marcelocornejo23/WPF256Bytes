Select GLN=a.Gln,ID=a.SupplierID,RAZONSOCIAL=a.Name,HABILITADO=a.Enabled,
	ACTIVO=a.Active,DIRECCION=a.AddressStreet,LOCALIDAD=b.name,PROVINCIA=c.Name,
	REMITOS=case when z.SupplierID is null then 'NO' else 'SI' end
From pur.Suppliers a
Left Outer Join gen.Cities b On a.CityID=b.CityID
Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
Left Outer Join [256SRV].[pur].[GLN] d On a.SupplierID=d.ERPLogAgentID
Left Outer Join [256SRV].[pur].[GLN] e On a.SupplierID=e.LogAgentID
Left Outer Join (Select SupplierID From pur.Receivings Group By SupplierID) z
	On a.SupplierID=z.SupplierID
Where gln in (
Select gln
From pur.Suppliers 
Where gln<>''
Group By gln
Having count(SupplierID)>1) 
	and d.ERPLogAgentID is null and e.LogAgentID is null
Order By gln

--ver que esten activos 
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) 
	Select a.SupplierID,10007
		From pur.Suppliers a
		Left Outer Join [256SRV].[pur].[GLN] b On a.SupplierID=b.ERPLogAgentID
		Where a.SupplierID<>10007 and a.Gln='7798157560005' and b.ERPLogAgentID is null
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) 
	Select a.SupplierID,10008
		From pur.Suppliers a
		Left Outer Join [256SRV].[pur].[GLN] b On a.SupplierID=b.ERPLogAgentID
		Where a.SupplierID<>10008 and a.Gln='7798144020000' and b.ERPLogAgentID is null
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (10013,451)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (405,182)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (79,86)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (810,128)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (805,10004)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (8014,8013)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (388,10009)
GO

--Select * From [pur].[LogAgentSupp] Where SupplierID=254
--Select * From [pur].[LogAgentSupp] Where SupplierID=264
--Select * From [pur].[LogAgentSupp] Where SupplierID=388
--Select * From [pur].[LogAgentSupp] Where SupplierID=403
--Select * From [pur].[LogAgentSupp] Where SupplierID=457
--Delete From [pur].[LogAgentSupp] Where SupplierID=254 and LogAgentID=10004
--Delete From [pur].[LogAgentSupp] Where SupplierID=264 and LogAgentID=10004
--Delete From [pur].[LogAgentSupp] Where SupplierID=388 and LogAgentID=10009
--Delete From [pur].[LogAgentSupp] Where SupplierID=403 and LogAgentID=10004
--Delete From [pur].[LogAgentSupp] Where SupplierID=414 and LogAgentID=10008
--Delete From [pur].[LogAgentSupp] Where SupplierID=449 and LogAgentID=10008
--Delete From [pur].[LogAgentSupp] Where SupplierID=457 and LogAgentID=10007
--GO

Update [pur].[LogAgentSupp]
	Set LogAgentID=z.LogAgentID
	From [pur].[LogAgentSupp]y,
	(Select ERPLogAgentID,LogAgentID
		From [256SRV].[pur].[GLN]) z
	Where y.LogAgentID=z.ERPLogAgentID
GO

Update [pur].[Suppliers] Set GLN='',ATypeID=0
	Where SupplierID In (Select ERPLogAgentID From [256SRV].[pur].[GLN])
GO

Update [pur].[Suppliers]
	Set GLN=z.GLN
	From [pur].[Suppliers] y,
	(Select a.SupplierID,b.GLN
		From [pur].[Suppliers] a
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On a.SupplierID=b.SupplierID
		Where a.GLN='' and a.SupplierID in
		(Select LogAgentID From [pur].[LogAgentSupp])
		and isnull(b.GLN,'')<>'' AND substring(b.gln,1,3)<>'111' and len(rtrim(b.gln))=13) z
	Where y.SupplierID=z.SupplierID
GO

Update [pur].[Suppliers]
	Set ATypeID=z.ATypeID
	From [pur].[Suppliers] y,
	(Select a.SupplierID,ATypeID=b.AgentID
		From [pur].[Suppliers] a
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On a.SupplierID=b.SupplierID
			and a.GLN=b.GLN
		Where a.GLN<>'' and a.ATypeID=0 and a.SupplierID in
		(Select LogAgentID From [pur].[LogAgentSupp])
		and isnull(b.AgentID,0)<>0) z
	Where y.SupplierID=z.SupplierID
GO

Update [pur].[Suppliers] Set GLN='',ATypeID=0 Where SupplierID In
	(Select Distinct a.SupplierID
	From [pur].[Suppliers] a
	Left Outer Join [pur].[Receivings] b On a.SupplierID=b.LogAgentID
	Where (a.GLN='' OR a.ATypeID=0) AND a.SupplierID in
	(Select LogAgentID From [pur].[LogAgentSupp])
	and b.LogAgentID is null)
GO	
Delete From [pur].[LogAgentSupp]Where LogAgentID In
	(Select Distinct a.SupplierID
	From [pur].[Suppliers] a
	Left Outer Join [pur].[Receivings] b On a.SupplierID=b.LogAgentID
	Where (a.GLN='' OR a.ATypeID=0) AND a.SupplierID in
	(Select LogAgentID From [pur].[LogAgentSupp])
	and b.LogAgentID is null)
GO

--0 AGENTES LOGISTICOS SIN GLN
Select SupplierID,Name,GLN,ATypeID
	From [pur].[Suppliers]
	Where (GLN='' OR ATypeID=0) AND SupplierID in
	(Select LogAgentID From [pur].[LogAgentSupp])
GO
