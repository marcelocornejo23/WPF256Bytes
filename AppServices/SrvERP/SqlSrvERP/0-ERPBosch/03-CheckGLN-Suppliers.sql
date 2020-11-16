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
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (231,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (232,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (235,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (237,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (352,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (402,10008)	
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (415,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (419,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (239,10007)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (245,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (251,10008)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (33,10026)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (43,10028)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (133,10012)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (186,10029)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (264,451)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (265,10014)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (305,10015)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (358,10007)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (239,10040)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (420,10009)
GO

Set Identity_Insert [256DRO].[pur].[Suppliers] On
Insert Into [256DRO].[pur].[Suppliers]
	(SupplierID,Name,TaxName,AddressStreet,IvaID,Cuit,SuppTypeID,CityID,GLN,ATypeID,BankID)
	Select Distinct 
		a.SupplierID,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,a.GLN,a.AgentID,BankID=0
		From [ERPBosch].[Purchasing].[Suppliers] a
		Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.GLN=b.gln_destino
		Left Outer Join [256DRO].[pur].[Suppliers] z On a.SupplierID=z.SupplierID
	Where z.SupplierID Is Null and a.gln<>'' and substring(a.gln,1,3)<>'111'
Set Identity_Insert [256DRO].[pur].[Suppliers] Off
GO

Update [256DRO].[pur].[Suppliers]
	Set ATypeID=z.ATypeID
	From [256DRO].[pur].[Suppliers] y,
	(Select a.SupplierID,ATypeID=b.AgentID
		From [256DRO].[pur].[Suppliers] a
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On a.SupplierID=b.SupplierID
		Where a.Gln<>'' and a.ATypeID=0 and b.AgentID>0) z
	Where y.SupplierID=z.SupplierID
GO

Update [256DRO].[pur].[Receivings]
	Set LogAgentID=z.LogAgentID
	From [256DRO].[pur].[Receivings] y,
	(Select ERPLogAgentID,LogAgentID
		From [256SRV].[pur].[GLN]) z
	Where y.LogAgentID=z.ERPLogAgentID
GO

