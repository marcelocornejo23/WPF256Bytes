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
GO
