--GLN REPETIDOS
Select GLN=a.Gln,ID=a.CustomerID,RAZONSOCIAL=a.Name,HABILITADO=a.Enabled,
	ACTIVO=a.Active,DIRECCION=a.AddressStreet,LOCALIDAD=b.name,PROVINCIA=c.Name,
	REMITOS=case when z.CustomerID is null then 'NO' else 'SI' end
From sal.Customers a
Left Outer Join gen.Cities b On a.CityID=b.CityID
Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
Left Outer Join [256SRV].[sal].[GLN] d On a.CustomerID=d.ERPLogAgentID
Left Outer Join [256SRV].[sal].[GLN] e On a.CustomerID=e.LogAgentID
Left Outer Join (Select CustomerID From sal.DispatchNotes Group By CustomerID) z
	On a.CustomerID=z.CustomerID
Where gln in (
Select gln
From sal.Customers 
Where gln<>''
Group By gln
Having count(customerid)>1) 
	and d.ERPLogAgentID is null and e.LogAgentID is null
Order By gln

--ver que esten activos 
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) 
--	Select a.CustomerID,2309
--		From sal.Customers a
--		Left Outer Join [256SRV].[sal].[GLN] b On a.CustomerID=b.ERPLogAgentID
--		Where a.CustomerID<>2309 and a.Gln='9990990400007' and b.ERPLogAgentID is null
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) 
--	Select a.CustomerID,454
--		From sal.Customers a
--		Left Outer Join [256SRV].[sal].[GLN] b On a.CustomerID=b.ERPLogAgentID
--		Where a.CustomerID<>454 and a.Gln='9991305500009' and b.ERPLogAgentID is null
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (1174,1146)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2554,3015)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (3030,1675)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2800,901)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2894,2572)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2047,2814)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (1241,432)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2906,1685)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2801,1685)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2611,11)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (3,2701)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2797,605)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (3030,1675)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2642,1126)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2799,2647)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2056,2553)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2798,1838)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (1996,2828)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (1809,2640)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2937,2202)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2670,120)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2674,120)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2936,2241)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (1902,1850)
--Insert Into [256SRV].[sal].[GLN]
--	(ERPLogAgentID,LogAgentID) Values (2713,2985)
--GO


--Select * From sal.LogAgentCust where customerid=2069
--Delete From [sal].[LogAgentCust] Where CustomerID=2069 and LogAgentID=2069
--GO

Update [sal].[LogAgentCust] 
	Set LogAgentID=z.LogAgentID
	From [sal].[LogAgentCust] y,
	(Select ERPLogAgentID,LogAgentID
		From [256SRV].[sal].[GLN]) z
	Where y.LogAgentID=z.ERPLogAgentID
GO

Update [sal].[Customers] Set GLN='',ATypeID=0
	Where CustomerID In (Select ERPLogAgentID From [256SRV].[sal].[GLN])
GO

Update [sal].[Customers]
	Set GLN=z.GLN
	From [sal].[Customers] y,
	(Select a.CustomerID,b.GLN
		From [sal].[Customers] a
		Left Outer Join [ERPBosch].[Sales].[Customers] b On a.CustomerID=b.CustomerID
		Where a.GLN='' and a.CustomerID in
		(Select LogAgentID From [sal].[LogAgentCust])
		and isnull(b.GLN,'')<>'' AND substring(b.gln,1,3)<>'111' and len(rtrim(b.gln))=13) z
	Where y.CustomerID=z.CustomerID
GO

Update [sal].[Customers]
	Set ATypeID=z.ATypeID
	From [sal].[Customers] y,
	(Select a.CustomerID,ATypeID=b.AgentID
		From [sal].[Customers] a
		Left Outer Join [ERPBosch].[Sales].[Customers] b On a.CustomerID=b.CustomerID
			and a.GLN=b.GLN
		Where a.GLN<>'' and a.ATypeID=0 and a.CustomerID in
		(Select LogAgentID From [sal].[LogAgentCust])
		and isnull(b.AgentID,0)<>0) z
	Where y.CustomerID=z.CustomerID
GO

Update [sal].[Customers] Set GLN='',ATypeID=0 Where CustomerID In
	(Select Distinct a.CustomerID
	From [sal].[Customers] a
	Left Outer Join [sal].[DispatchNotes] b On a.CustomerID=b.LogAgentID
	Left Outer Join [sal].[Invoices] c On a.CustomerID=c.LogAgentID
	Where (a.GLN='' OR a.ATypeID=0) AND a.CustomerID in
	(Select LogAgentID From [sal].[LogAgentCust])
	and b.LogAgentID is null and c.LogAgentID is null)
GO	
Delete From [sal].[LogAgentCust] Where LogAgentID In
	(Select Distinct a.CustomerID
	From [sal].[Customers] a
	Left Outer Join [sal].[DispatchNotes] b On a.CustomerID=b.LogAgentID
	Left Outer Join [sal].[Invoices] c On a.CustomerID=c.LogAgentID
	Where (a.GLN='' OR a.ATypeID=0) AND a.CustomerID in
	(Select LogAgentID From [sal].[LogAgentCust])
	and b.LogAgentID is null and c.LogAgentID is null)
GO

--9 AGENTES LOGISTICOS SIN GLN
Select CustomerID,Name,GLN,ATypeID
	From [sal].[Customers]
	Where (GLN='' OR ATypeID=0) AND CustomerID in
	(Select LogAgentID From [sal].[LogAgentCust])
GO

-- 9 AGENTES SIN TRAZABILIDAD
Update [sal].[Customers] Set ATypeID=9
	Where CustomerID In (Select CustomerID
	From [sal].[Customers]
	Where (GLN='' OR ATypeID=0) AND CustomerID in
	(Select LogAgentID From [sal].[LogAgentCust]))
GO

--0 REGISTROS EN SNT SIN AGENTE
Select a.DocID,b.CustomerID,a.gln_destino
From [snt].[TransacInf] a
Left Outer Join [sal].[DispatchNotes] b On a.DocID=b.DocID
Where a.Doc='RV' and b.LogAgentID In (Select CustomerID
	From [sal].[Customers]
	Where (GLN='' OR ATypeID=0) AND CustomerID in
	(Select LogAgentID From [sal].[LogAgentCust]))
GO

--0 REGISTROS EN SNT SIN AGENTE
Select a.DocID,b.CustomerID,a.gln_destino
From [snt].[TransacInf] a
Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
Where a.Doc='FV' and b.LogAgentID In (Select CustomerID
	From [sal].[Customers]
	Where (GLN='' OR ATypeID=0) AND CustomerID in
	(Select LogAgentID From [sal].[LogAgentCust]))
GO


--VERIFICACION FINAL GLN REPETIDOS
Select GLN=a.Gln,ID=a.CustomerID,RAZONSOCIAL=a.Name,HABILITADO=a.Enabled,
	ACTIVO=a.Active,DIRECCION=a.AddressStreet,LOCALIDAD=b.name,PROVINCIA=c.Name,
	REMITOS=case when z.CustomerID is null then 'NO' else 'SI' end
From sal.Customers a
Left Outer Join gen.Cities b On a.CityID=b.CityID
Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
Left Outer Join (Select CustomerID From sal.DispatchNotes Group By CustomerID) z
	On a.CustomerID=z.CustomerID
Where gln in (
Select gln
From sal.Customers 
Where gln<>''
Group By gln
Having count(customerid)>1) 
Order By gln