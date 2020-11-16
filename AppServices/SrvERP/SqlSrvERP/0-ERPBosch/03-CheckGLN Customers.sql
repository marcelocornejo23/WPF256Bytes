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
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3083,454)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3025,454)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3031,454)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (3079,2899)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (1819,2931)
Insert Into [256SRV].[sal].[GLN]
	(ERPLogAgentID,LogAgentID) Values (2622,2863)
GO


Set Identity_Insert [256DRO].[sal].[Customers] On
Insert Into [256DRO].[sal].[Customers]
	(CustomerID,Name,TaxName,AddressStreet,IvaID,Cuit,CustTypeID,CityID,PayTypeID,GLN,ATypeID)
	Select Distinct 
		a.CustomerID,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.CustTypeID,a.CityID,a.PayTypeID,a.GLN,a.AgentID
		From [ERPBosch].[Sales].[Customers] a
		Left Outer Join [MTSBosch].[Trace].[AnmatTransc] b On a.GLN=b.gln_destino
		Left Outer Join [256DRO].[sal].[Customers] z On a.CustomerID=z.CustomerID
	Where z.CustomerID Is Null and a.gln<>'' and substring(a.gln,1,3)<>'111'
		and a.CustomerID Not in (3083,3025,3031,3079)
Set Identity_Insert [256DRO].[sal].[Customers] Off
GO


Select * From [256DRO].[sal].[Customers] Where GLN<>'' and ATypeID=0
Update [256DRO].[sal].[Customers]
	Set ATypeID=z.ATypeID
	From [256DRO].[sal].[Customers] y,
	(Select a.CustomerID,ATypeID=b.AgentID
		From [256DRO].[sal].[Customers] a
		Left Outer Join [ERPBosch].[Sales].[Customers] b On a.CustomerID=b.CustomerID
		Where a.Gln<>'' and a.ATypeID=0 and b.AgentID>0) z
	Where y.CustomerID=z.CustomerID
GO

Update [256DRO].[sal].[DispatchNotes] 
	Set LogAgentID=z.LogAgentID
	From [256DRO].[sal].[DispatchNotes] y,
	(Select ERPLogAgentID,LogAgentID
		From [256SRV].[sal].[GLN]) z
	Where y.LogAgentID=z.ERPLogAgentID
GO

Update [256DRO].[sal].[Customers] Set GLN='9992195600275',ATypeID=8 Where CustomerID=2188
Update [256DRO].[sal].[Customers] Set GLN='9992195600213',ATypeID=8 Where CustomerID=2365
GO



Insert Into [256SRV].[sal].[GLN] (ERPLogAgentID,LogAgentID) Values (2570,1126)
Insert Into [256SRV].[sal].[GLN] (ERPLogAgentID,LogAgentID) Values (2895,2896)
Insert Into [256SRV].[sal].[GLN] (ERPLogAgentID,LogAgentID) Values (3094,1091)
Update [256DRO].[sal].[Customers] Set Gln='9991277000002',ATypeID=3 Where CustomerID=2273
Update [256DRO].[sal].[Customers] Set Gln='9990440790016',ATypeID=3 Where CustomerID=2857
Update [256DRO].[sal].[Customers] Set Gln='9990535580003',ATypeID=3 Where CustomerID=3096
Update [256DRO].[sal].[Customers] Set Gln='',ATypeID=0 Where CustomerID=2895
Update [256DRO].[sal].[Customers] Set Gln='9990520010003',ATypeID=3 Where CustomerID=2903
Update [256DRO].[sal].[Customers] Set Gln='9990400780002',ATypeID=3 Where CustomerID=3040
Update [256DRO].[sal].[Customers] Set Gln='',ATypeID=0 Where CustomerID=3094  
Update [256DRO].[sal].[Customers] Set Gln='',ATypeID=99 Where CustomerID In (3011,2871,2922,2939,3029,3043,3051,3052,3056,3085,1247,1634,2263,2326,2684,2715,2729,2783,2866,2805)
GO

Update [256DRO].[sal].[DispatchNotes]
	Set LogAgentID=z.LogAgentID
	From [256DRO].[sal].[DispatchNotes] y,
	(Select ERPLogAgentID,LogAgentID
		From [256SRV].[sal].[GLN]) z
	Where y.LogAgentID=z.ERPLogAgentID
GO