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

--corregir
Update [256DRO].[pur].[Receivings] Set LogAgentID=804 Where DocID In (2684,2762,2863,2864,3206,3207,3536,7016) and LogAgentID=27
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=804 Where DocNo In (2684,2762,2863,2864,3206,3207,3536,7016) and LogAgentID=27
Update [256DRO].[pur].[Receivings] Set LogAgentID=10011 Where DocID In (148,164,208,221,259,324,353,382,397,538,628,716,787,797,862,900,1013) and LogAgentID=101
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=10011 Where DocNo In (148,164,208,221,259,324,353,382,397,538,628,716,787,797,862,900,1013) and LogAgentID=101
Update [256DRO].[pur].[Receivings] Set LogAgentID=800 Where DocID In (1895,2071,2083,2119,2130,2143,2242) and LogAgentID=10
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=800 Where DocNo In (1895,2071,2083,2119,2130,2143,2242) and LogAgentID=10
Update [256DRO].[pur].[Receivings] Set LogAgentID=801 Where DocID In (2245) and LogAgentID=422
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=801 Where DocNo In (2245) and LogAgentID=422
Update [256DRO].[pur].[Receivings] Set LogAgentID=801 Where DocID In (119) and LogAgentID=182
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=801 Where DocNo In (119) and LogAgentID=182
Update [256DRO].[pur].[Receivings] Set LogAgentID=305 Where DocID In (702,18689,19700) and LogAgentID=10015
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=305 Where DocNo In (702,18689,19700) and LogAgentID=10015
GO


Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (401,189)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (406,802)
Insert Into [256SRV].[pur].[GLN]
	(ERPLogAgentID,LogAgentID) Values (10040,470)
GO

Delete [256SRV].[pur].[GLN] Where ERPLogAgentID=251
Delete [256SRV].[pur].[GLN] Where ERPLogAgentID=245
Delete [256SRV].[pur].[GLN] Where ERPLogAgentID=33
Delete [256SRV].[pur].[GLN] Where ERPLogAgentID=305
Insert Into [256SRV].[pur].[GLN] (ERPLogAgentID,LogAgentID) Values (251,10007)
Insert Into [256SRV].[pur].[GLN] (ERPLogAgentID,LogAgentID) Values (245,10007)
GO

Update [256DRO].[pur].[Suppliers] Set Gln='',ATypeID=99 Where SupplierID In (64,201,254,380,448)
GO

Update [256DRO].[pur].[Suppliers] Set Gln='7798168450005',ATypeID=1 Where SupplierID=47
Update [256DRO].[pur].[Suppliers] Set Gln='7798169050006',ATypeID=1 Where SupplierID=55
Update [256DRO].[pur].[Suppliers] Set Gln='7798166400002',ATypeID=1 Where SupplierID=383
Update [256DRO].[pur].[Suppliers] Set Gln='7798167330001',ATypeID=1 Where SupplierID=312
Update [256DRO].[pur].[Suppliers] Set Gln='7795356000004',ATypeID=5 Where SupplierID=223
Update [256DRO].[pur].[Suppliers] Set Gln='7795381000000',ATypeID=5 Where SupplierID=258
Update [256DRO].[pur].[Suppliers] Set Gln='7795316000006',ATypeID=5 Where SupplierID=410
Update [256DRO].[pur].[Suppliers] Set Gln='7796363000001',ATypeID=5 Where SupplierID=129
Update [256DRO].[pur].[Suppliers] Set Gln='7798131890005',ATypeID=5 Where SupplierID=408
Update [256DRO].[pur].[Suppliers] Set Gln='7792069000000',ATypeID=5 Where SupplierID=356
Update [256DRO].[pur].[Suppliers] Set Gln='7793397000014',ATypeID=5 Where SupplierID=394
Update [256DRO].[pur].[Suppliers] Set Gln='7798084680012',ATypeID=5 Where SupplierID=33
Update [256DRO].[pur].[Suppliers] Set Gln='7795320000009',ATypeID=5 Where SupplierID=305
GO

Update [256DRO].[pur].[Suppliers] Set Gln='7798165540006',ATypeID=1 Where SupplierID=400
Update [ERPBosch].[Purchasing].[Receivings] Set SupplierID=400,LogAgentID=400 Where DocNo=186
Update [256DRO].[pur].[Receivings] Set SupplierID=400,LogAgentID=400 Where DocID=186
GO

Update [256DRO].[pur].[Suppliers] Set Gln='9990420400003',ATypeID=5 Where SupplierID=107
Update [256DRO].[pur].[Suppliers] Set Gln='7798112470004',ATypeID=5 Where SupplierID=333
Update [256DRO].[pur].[Suppliers] Set Gln='',ATypeID=0 Where SupplierID=443
Insert Into [256SRV].[pur].[GLN] (ERPLogAgentID,LogAgentID) Values (443,333)
GO

Update [256DRO].[pur].[Suppliers] Set Gln='7794428000003',ATypeID=5 Where SupplierID=385
Update [256DRO].[pur].[Suppliers] Set Gln='9990380990002',ATypeID=5 Where SupplierID=421
Insert Into [256SRV].[pur].[GLN] (ERPLogAgentID,LogAgentID) Values (809,128)
Insert Into [256SRV].[pur].[GLN] (ERPLogAgentID,LogAgentID) Values (437,444)
GO

Set Identity_Insert [256DRO].[pur].[Suppliers] On
Insert Into [256DRO].[pur].[Suppliers]
	(SupplierID,Name,TaxName,AddressStreet,IvaID,Cuit,SuppTypeID,CityID,GLN,ATypeID,BankID)
	Select SupplierID=3000,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,GLN='7798050060008',a.AgentID,BankID=0
		From [ERPBosch].[Purchasing].[Suppliers] a
		Where a.SupplierID=85
Insert Into [256DRO].[pur].[Suppliers]
	(SupplierID,Name,TaxName,AddressStreet,IvaID,Cuit,SuppTypeID,CityID,GLN,ATypeID,BankID)
	Select SupplierID=3001,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,GLN='7798183070028',a.AgentID,BankID=0
		From [ERPBosch].[Purchasing].[Suppliers] a
		Where a.SupplierID=412
Insert Into [256DRO].[pur].[Suppliers]
	(SupplierID,Name,TaxName,AddressStreet,IvaID,Cuit,SuppTypeID,CityID,GLN,ATypeID,BankID)
	Select SupplierID=3002,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,GLN='7798183070035',a.AgentID,BankID=0
		From [ERPBosch].[Purchasing].[Suppliers] a
		Where a.SupplierID=412
Set Identity_Insert [256DRO].[pur].[Suppliers] Off
GO

Set Identity_Insert [ERPBosch].[Purchasing].[Suppliers] On
Insert Into [ERPBosch].[Purchasing].[Suppliers]
	(SupplierID,Name,TaxName,Address,IvaID,Cuit,SuppTypeID,CityID,GLN,AgentID)
	Select SupplierID=3000,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,GLN='7798050060008',a.AgentID
		From [ERPBosch].[Purchasing].[Suppliers] a
		Where a.SupplierID=85
Insert Into [ERPBosch].[Purchasing].[Suppliers]
	(SupplierID,Name,TaxName,Address,IvaID,Cuit,SuppTypeID,CityID,GLN,AgentID)
	Select SupplierID=3001,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,GLN='7798183070028',a.AgentID
		From [ERPBosch].[Purchasing].[Suppliers] a
		Where a.SupplierID=412
Insert Into [ERPBosch].[Purchasing].[Suppliers]
	(SupplierID,Name,TaxName,Address,IvaID,Cuit,SuppTypeID,CityID,GLN,AgentID)
	Select SupplierID=3002,a.Name,a.TaxName,a.Address,a.IvaID,a.Cuit,a.SuppTypeID,a.CityID,GLN='7798183070035',a.AgentID
		From [ERPBosch].[Purchasing].[Suppliers] a
		Where a.SupplierID=412
Set Identity_Insert [ERPBosch].[Purchasing].[Suppliers] Off
GO


Update [256DRO].[pur].[Receivings] Set LogAgentID=3000 Where DocID In (227,264,365,383,445,446,447,502,581,645) and LogAgentID=85
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=3000 Where DocNo In (227,264,365,383,445,446,447,502,581,645) and LogAgentID=85
Update [256DRO].[pur].[Receivings] Set LogAgentID=3001 Where DocID In (17556) and LogAgentID=412
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=3001 Where DocNo In (17556) and LogAgentID=412
Update [256DRO].[pur].[Receivings] Set LogAgentID=3002 Where DocID In (19507) and LogAgentID=412
Update [ERPBosch].[purchasing].[Receivings] Set LogAgentID=3002 Where DocNo In (19507) and LogAgentID=412
GO

--procesar
Update [sal].[Customers] Set GLN='',ATypeID=0
	Where CustomerID In (Select ERPLogAgentID From [256SRV].[sal].[GLN])
		and GLN<>''
GO
Update [pur].[Suppliers] Set GLN='',ATypeID=0
	Where SupplierID In (Select ERPLogAgentID From [256SRV].[pur].[GLN])
		and GLN<>''
GO

Update [256DRO].[pur].[Receivings]
	Set LogAgentID=z.LogAgentID
	From [256DRO].[pur].[Receivings] y,
	(Select ERPLogAgentID,LogAgentID
		From [256SRV].[pur].[GLN]) z
	Where y.LogAgentID=z.ERPLogAgentID
GO

Update [256DRO].[pur].[Receivings]
	Set LogAgentID=z.LogAgentID
	From [256DRO].[pur].[Receivings] y,
	(Select a.DocID,LogAgentID=f.SupplierID
	From [256DRO].[pur].[Receivings] a
	Left Outer Join [256DRO].[pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
	Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On a.LogAgentID=c.SupplierID
	Left Outer Join [ERPBosch].[Purchasing].[Receivings] d On a.DocID=d.DocNo
	Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='IC' and d.DocID=e.DocID
		and e.state='' and e.ErrMsg=''
	Left Outer Join [256DRO].[pur].[Suppliers] f On e.gln_origen=f.Gln
	Left Outer Join [256DRO].[pur].[Suppliers] g On a.LogAgentID=g.SupplierID
	Where b.LogAgentID is null and f.SupplierID in (10002,10003)) z
	Where y.DocID=z.DocID
GO


