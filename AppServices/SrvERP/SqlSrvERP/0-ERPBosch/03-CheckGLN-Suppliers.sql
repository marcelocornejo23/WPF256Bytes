Update [256DRO].[pur].[Suppliers]
	Set Cuit=''
	From [256DRO].[pur].[Suppliers]
	Where Cuit='11111111111'
Update [256DRO].[pur].[Suppliers]
	Set GLN=''
	From [256DRO].[pur].[Suppliers]
	Where substring(GLN,1,3)='111' OR
		(GLN<>'' and len(rtrim(GLN))<13)
Update [256DRO].[pur].[Suppliers]
	Set GLN=z.GLN
	From [256DRO].[pur].[Suppliers] y,
	(Select a.SupplierID,
		CUIT=case when substring(a.Cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
		GLN=case when substring(a.GLN,1,3)='111' then '' 
			when GLN<>'' and len(rtrim(GLN))<13 then '' else a.GLN end
		From [ERPBosch].[Purchasing].[Suppliers] a
		Left Outer Join (Select ID From 
			(Select SupplierID as ID From [ERPBosch].[Purchasing].[Receivings] Group By SupplierID
			Union
			Select LogAgentID as ID  From [ERPBosch].[Purchasing].[Receivings] Group By LogAgentID) y
			Group By ID) b on a.SupplierID=b.id 
		Where b.ID is not null) z
	Where y.SupplierID=z.SupplierID and y.Cuit=z.Cuit
		and y.GLN='' and z.GLN<>''
Update [256DRO].[pur].[Suppliers]
	Set Name=z.Name,TaxName=z.TaxName,AddressStreet=z.Address,CityID=z.CityID,
		PostalCode=z.PostalCode,Phone=z.Phone,Cuit=z.Cuit,GLN=z.GLN,
		SuppTypeID=z.SuppTypeID,UpdUser=z.UpdUser,UpdDate=z.UpdDate
	From [256DRO].[pur].[Suppliers] y,
	(Select SupplierID,Name,TaxName,Address,CityID,PostalCode,
		Phone,Cuit,GLN,AgentID,SuppTypeID,UpdUser,UpdDate
		From [ERPBosch].[Purchasing].[Suppliers]
		Where SupplierID in (480,812,814)) z
	Where y.SupplierID=z.SupplierID and y.Cuit<>z.Cuit
GO

Insert Into [256DRO].[pur].[LogAgentSupp]
	(SupplierID,LogAgentID,Active,UpdUser,UpdDate)
	Select SupplierID=[256SRV].[erp].[ufnGetSupplierID](a.SupplierID),
		LogAgentID=[256SRV].[erp].[ufnGetSupplierID](a.LogAgentID),
		a.Active,a.UpdUser,a.UpdDate
		From [ERPBosch].[Purchasing].[Suppliers] a
		Left Outer Join [256DRO].[pur].[LogAgentSupp] b On 
			[256SRV].[erp].[ufnGetSupplierID](a.SupplierID)=b.SupplierID and
			[256SRV].[erp].[ufnGetSupplierID](a.LogAgentID)=b.LogAgentID
	Where a.LogAgentID>0 and b.LogAgentID is null
GO


-- 9 PROVEEDORES NO VINCULADOS POR GLN (RESUELTO 10040)
Select a.SupplierID,a.Name,a.Cuit,a.GLN,b.Name,b.Cuit,b.GLN
From (
Select a.SupplierID,a.Name,
	CUIT=case when substring(a.Cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
	GLN=case when substring(a.GLN,1,3)='111' then '' else a.GLN end,
	FromERP=case when b.ID is null then 0 else 1 end
From [ERPBosch].[Purchasing].[Suppliers] a
Left Outer Join (Select ID From 
	(Select SupplierID as ID From [ERPBosch].[Purchasing].[Receivings] Group By SupplierID
	Union
	Select LogAgentID as ID  From [ERPBosch].[Purchasing].[Receivings] Group By LogAgentID) y
	Group By ID) b on a.SupplierID=b.id) a
Left Outer Join [256DRO].[pur].[Suppliers]b On a.SupplierID=b.SupplierID
Where a.FromERP=1
	and (a.Cuit<>b.Cuit or a.GLN<>b.GLN)
GO
