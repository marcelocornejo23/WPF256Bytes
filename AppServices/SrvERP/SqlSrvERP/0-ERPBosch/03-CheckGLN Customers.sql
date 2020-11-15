-- 6 CLIENTES NO VINCULADOS POR GLN
Select a.CustomerID,a.Name,a.Cuit,a.GLN,b.Name,b.Cuit,b.GLN
From (
Select a.CustomerID,a.Name,
	CUIT=case when substring(a.Cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
	GLN=case when substring(a.GLN,1,3)='111' then '' else a.GLN end,
	FromERP=case when b.ID is null then 0 else 1 end
From [ERPBosch].[Sales].[Customers] a
Left Outer Join (Select ID From 
	(Select CustomerID as ID From [ERPBosch].[Sales].[Remits] Group By CustomerID
	Union
	Select LogAgentID as ID  From [ERPBosch].[Sales].[Remits] Group By LogAgentID
	Union
	Select CustomerID as ID  From [ERPBosch].[Sales].[Invoices] Group By CustomerID
	Union
	Select LogAgentID as ID  From [ERPBosch].[Sales].[Invoices] Group By LogAgentID) y
	Group By ID) b on a.customerid=b.id) a
Left Outer Join [256DRO].[sal].[Customers] b On a.CustomerID=b.CustomerID
Where a.FromERP=1
	and (a.Cuit<>b.Cuit or a.GLN<>b.GLN)
GO

--ver que esten activos 
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) 
	Select a.CustomerID,2309
		From sal.Customers a
		Left Outer Join [256SRV].[sal].[GLN] b On a.CustomerID=b.ERPLogAgentID
		Where a.CustomerID<>2309 and a.Gln='9990990400007' and b.ERPLogAgentID is null
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) 
	Select a.CustomerID,454
		From sal.Customers a
		Left Outer Join [256SRV].[sal].[GLN] b On a.CustomerID=b.ERPLogAgentID
		Where a.CustomerID<>454 and a.Gln='9991305500009' and b.ERPLogAgentID is null
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (1174,1146)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2554,3015)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3030,1675)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2800,901)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2894,2572)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2047,2814)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (1241,432)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2906,1685)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2801,1685)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2611,11)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3,2701)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2797,605)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3030,1675)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2642,1126)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2799,2647)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2056,2553)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2798,1838)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (1996,2828)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (1809,2640)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2937,2202)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2670,120)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2674,120)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2936,2241)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (1902,1850)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2713,2985)
GO
