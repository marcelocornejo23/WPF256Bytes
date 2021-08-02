--PRODUCTOS QUE TIENEN EL MISMO TROQUEL QUE PRODUCTOS DE ALFABETA
--SE DEBEN AGREGAR     
--Insert Into [256SRV].[erp].[Products] (ERPProductID,ProductID) Values (56899,100112) 
Select ProductID=x.productid,ERPProductID=a.ProductID,b.Name,b.Detail,b.Active,b.BarCode,b.Gtin,
	Troquel=case when b.Troquel=0 then '' else convert(char(7),b.Troquel) end,
	Certificate=case when b.Certificate=0 then '' else convert(char(7),b.Certificate) end,
	b.LaboratoryID,b.DrugID,DosageID=b.PShapeID,AMethID=b.AWayID,
	TClassID=b.PActID,MUnitID=b.PUnitID,
	CTypeID=case when b.CTypeID='A' then 9 when b.CTypeID=0 then 1
		when b.CTypeID>5 then b.CTypeID-1 else b.CTypeID end,
	b.STypeID,b.UTypeID,b.ZTypeID,b.Power,CTempID=case when b.Cold=1 then 2 else 1 end,
	SNTInf=0,b.Units,b.UnitFrac,b.UnitPack,b.UnimFrac,
	PPrice=isnull(b.UnitPrice,0),PPriceDate=b.DateValidity,
	LastCost=b.LCost,LastCostDate=b.DateLCost,AverageCost=b.ACost,
	CreUser=b.UpdUser,CreDate=b.UpdDate
	From [ERPBosch].[Purchasing].[ReceivingDetails] a
	Left Outer Join [ERPBosch].[Products].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [256DRO].[pro].[Products] x On case when b.Troquel=0 then '' else convert(char(7),b.Troquel) end=x.Troquel
		and x.Troquel<>'' and b.productid<>x.productid
	Left Outer Join [256SRV].[erp].[Products] y On a.ProductID=y.ERPProductID
	Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.ProductID
	Where z.ProductID is null and y.ERPProductID is null and x.ProductID is not null
	Group By a.ProductID,b.Name,b.Detail,b.Active,b.Troquel,
	b.BarCode,b.Gtin,b.Certificate,b.LaboratoryID,b.DrugID,b.PShapeID,b.AWayID,
	b.PActID,b.PUnitID,b.CTypeID,b.STypeID,b.UTypeID,b.ZTypeID,b.Power,b.Cold,
	b.Units,b.UnitFrac,b.UnitPack,b.UnimFrac,b.UnitPrice,b.DateValidity,
	b.LCost,b.DateLCost,b.ACost,b.UpdUser,b.UpdDate,x.productid

--PRODUCTOS QUE TIENEN EL MISMO CODIGO DE BARRA QUE PRODUCTOS DE ALFABETA
--SE DEBEN AGREGAR Insert Into [256SRV].[erp].[Products]	(ERPProductID,ProductID)
Select ProductID=x.productid,ERPProductID=a.ProductID,b.Name,b.Detail,b.Active,b.BarCode,b.Gtin,
	Troquel=case when b.Troquel=0 then '' else convert(char(7),b.Troquel) end,
	Certificate=case when b.Certificate=0 then '' else convert(char(7),b.Certificate) end,
	b.LaboratoryID,b.DrugID,DosageID=b.PShapeID,AMethID=b.AWayID,
	TClassID=b.PActID,MUnitID=b.PUnitID,
	CTypeID=case when b.CTypeID='A' then 9 when b.CTypeID=0 then 1
		when b.CTypeID>5 then b.CTypeID-1 else b.CTypeID end,
	b.STypeID,b.UTypeID,b.ZTypeID,b.Power,CTempID=case when b.Cold=1 then 2 else 1 end,
	SNTInf=0,b.Units,b.UnitFrac,b.UnitPack,b.UnimFrac,
	PPrice=isnull(b.UnitPrice,0),PPriceDate=b.DateValidity,
	LastCost=b.LCost,LastCostDate=b.DateLCost,AverageCost=b.ACost,
	CreUser=b.UpdUser,CreDate=b.UpdDate
	From [ERPBosch].[Purchasing].[ReceivingDetails] a
	Left Outer Join [ERPBosch].[Products].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [256DRO].[pro].[Products] x On b.BarCode=x.BarCode 
		and b.ProductID<>x.ProductID and x.BarCode<>''
	Left Outer Join [256SRV].[erp].[Products] y On a.ProductID=y.ERPProductID
	Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.ProductID
	Where z.ProductID is null and y.ERPProductID is null and x.ProductID is not null
	Group By a.ProductID,b.Name,b.Detail,b.Active,b.Troquel,
	b.BarCode,b.Gtin,b.Certificate,b.LaboratoryID,b.DrugID,b.PShapeID,b.AWayID,
	b.PActID,b.PUnitID,b.CTypeID,b.STypeID,b.UTypeID,b.ZTypeID,b.Power,b.Cold,
	b.Units,b.UnitFrac,b.UnitPack,b.UnimFrac,b.UnitPrice,b.DateValidity,
	b.LCost,b.DateLCost,b.ACost,b.UpdUser,b.UpdDate,x.productid

--Insert Into [256SRV].[erp].[Products] (ProductID,ERPProductID) Values (58619,100105)
--Insert Into [256SRV].[erp].[Products] (ProductID,ERPProductID) Values (58620,100113)


Select a.ProductID,a.name,a.detail,a.troquel,a.barcode,a.gtin,b.productid,b.name,b.detail,b.troquel,b.barcode,b.gtin,d.name,e.name
From [ERPBosch].[Products].[Products] a
Left Outer Join [256DRO].[pro].[Products] b On a.BarCode=b.BarCode and a.BarCode<>'' and b.BarCode<>''
Left Outer Join [256SRV].[erp].[Products] c On a.ProductID=c.ERPProductID
Left Outer Join [256DRO].[alf].[Laboratories] d On b.LaboratoryID=d.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] e On b.DrugID=e.DrugID
Where a.ProductID<>b.ProductID and b.ProductID is not null
and a.productid>60000 and c.ERPProductID is null
order by a.name 

-- 330 ver troqueles cortos en rosfar, ver sntinf en products y gtin en blanco
Select a.ProductID,a.Name,a.Detail,a.BarCode,a.Gtin,a.troquel,a.SNTInf,b.BarCode,b.Gtin,b.troquel,b.name,b.detail,b.InfAnmat 
From [256DRO].[pro].[Products] a
Left Outer Join [ERPRosfar].[Products].[Products] b On a.ProductID=b.ProductID
Where a.gtin='' and b.gtin<>'' and a.barcode=''

--106
Select a.ProductID,a.Name,a.Detail,a.BarCode,a.Gtin,a.troquel,a.SNTInf,b.BarCode,b.Gtin,b.troquel,b.name,b.detail,b.InfAnmat 
From [256DRO].[pro].[Products] a
Left Outer Join [ERPRosfar].[Products].[Products] b On a.ProductID=b.ProductID
Where a.gtin='' and b.gtin<>'' and a.barcode<>'' and a.BarCode<>b.BarCode


--solo hay 26
Update [256DRO].[pro].[Products]
	Set BarCode=z.BarCode,Gtin=z.Gtin,SNTInf=z.SNTInf
	From [256DRO].[pro].[Products] y,
	(Select a.ProductID,b.BarCode,b.Gtin,SNTInf=b.InfAnmat 
		From [256DRO].[pro].[Products] a
		Left Outer Join [ERPRosfar].[Products].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [256DRO].[pro].[Products] c On b.BarCode=c.BarCode 
			and b.ProductID<>c.ProductID
		Where a.gtin='' and b.gtin<>'' and a.barcode=''
			and c.ProductID is null) z
	Where y.ProductID=z.ProductID
GO
