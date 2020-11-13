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
