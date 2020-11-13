--409
Update pro.Products
	Set Name=z.Name,Detail=z.Detail,
		HTypeID=z.HTypeID,CTempID=z.CTempID,
		LaboratoryID=z.LaboratoryID,DrugID=z.DrugID,
		MUnitID=z.MUnitID,Units=z.Units,
		UTypeID=z.UTypeID,DosageID=z.DosageID,
		AMethID=z.AMethID,CTypeID=z.CTypeID,
		STypeID=z.STypeID,ZTypeID=z.ZTypeID,
		TClassID=z.TClassID
	From pro.Products y,
	(Select a.ProductID,a.Name,a.Detail,Units=isnull(a.Units,1),
		Troquel=case when convert(bigint,isnull(a.troquel,0))=0 then '' 
			else convert(varchar(10),convert(bigint,isnull(a.troquel,0))) end,
		Certificate=case when convert(bigint,isnull(a.Certificate,0))=0 then '' 
			else convert(varchar(10),convert(bigint,isnull(a.Certificate,0))) end,
		BarCode=case when convert(bigint,isnull(a.BarCode,0))=0 then '' 
			else convert(varchar(13),convert(bigint,isnull(a.BarCode,0))) end,
		Gtin=case when convert(bigint,isnull(a.Gtin,0))=0 then '' 
			else convert(varchar(14),convert(bigint,isnull(a.Gtin,0))) end,
		a.SNTInf,
		HTypeID=isnull(a.HTypeID,0),Comercializacion=isnull(a.Comercializacion,''),
		CTempID=isnull(a.CTempID,0),Temperatura=isnull(a.Temperatura,''),
		LaboratoryID=isnull(a.LaboratoryID,0),Laboratorio=isnull(a.Laboratorio,''),
		DrugID=isnull(a.DrugID,0),Droga=isnull(a.Droga,''),Power=isnull(a.Power,''),
		MUnitID=isnull(a.MUnitID,0),UnidadMedida=isnull(a.UnidadMedida,''),
		UTypeID=isnull(a.UTypeID,0),TipoUnidades=isnull(a.TipoUnidades,''),
		DosageID=isnull(a.DosageID,0),Presentacion=isnull(a.Presentacion,''),
		AMethID=isnull(a.AMethID,0),ViaAdministracion=isnull(a.ViaAdministracion,''),
		CTypeID=isnull(a.CTypeID,0),TipoControl=isnull(a.TipoControl,''),
		STypeID=isnull(a.STypeID,0),TipoVenta=isnull(a.TipoVenta,''),
		ZTypeID=isnull(a.ZTypeID,0),Tamano=isnull(Tamaño,''),
		TClassID=isnull(a.TClassID,0),AccionTerapeutica=isnull(AccionTerapeutica,'')
	From tmp.ProdClaudia a) z
	Where y.ProductID=z.ProductID
GO

Select count(productid) From pro.Products where AlfaBetaID>0
Select count(productid) From pro.Products where AlfaBetaID=0
GO

Select a.ProductID,a.Name,a.Detail,a.Units,
	Troquel=case when convert(bigint,isnull(a.troquel,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.troquel,0))) end,
	Certificate=case when convert(bigint,isnull(a.Certificate,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.Certificate,0))) end,
	BarCode=case when convert(bigint,isnull(a.BarCode,0))=0 then '' 
		else convert(varchar(13),convert(bigint,isnull(a.BarCode,0))) end,
	Gtin=case when convert(bigint,isnull(a.Gtin,0))=0 then '' 
		else convert(varchar(14),convert(bigint,isnull(a.Gtin,0))) end,
	a.SNTInf,
	HTypeID=isnull(a.HTypeID,0),Comercializacion=isnull(a.Comercializacion,''),
	a.CTempID,Temperatura=isnull(a.Temperatura,''),
	a.LaboratoryID,Laboratorio=isnull(a.Laboratorio,''),
	a.DrugID,Droga=isnull(a.Droga,''),Power=isnull(a.Power,''),
	a.MUnitID,UnidadMedida=isnull(a.UnidadMedida,''),a.Units,
	a.UTypeID,TipoUnidades=isnull(a.TipoUnidades,''),
	a.DosageID,Presentacion=isnull(a.Presentacion,''),
	a.AMethID,ViaAdministracion=isnull(a.ViaAdministracion,''),
	a.CTypeID,TipoControl=isnull(a.TipoControl,''),
	a.STypeID,TipoVenta=isnull(a.TipoVenta,''),
	a.ZTypeID,Tamano=isnull(Tamaño,''),
	a.TClassID,AccionTerapeutica=isnull(AccionTerapeutica,'')
From tmp.ProdClaudia a
GO




Select b.ProductID,b.Name,b.Detail,b.Units,
	a.ProductID,a.Name,a.Detail,a.Units,
	Troquel=case when convert(bigint,isnull(a.troquel,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.troquel,0))) end,
	Certificate=case when convert(bigint,isnull(a.Certificate,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.Certificate,0))) end,
	BarCode=case when convert(bigint,isnull(a.BarCode,0))=0 then '' 
		else convert(varchar(13),convert(bigint,isnull(a.BarCode,0))) end,
	Gtin=case when convert(bigint,isnull(a.Gtin,0))=0 then '' 
		else convert(varchar(14),convert(bigint,isnull(a.Gtin,0))) end,
	a.SNTInf,
	HTypeID=isnull(a.HTypeID,0),Comercializacion=isnull(a.Comercializacion,''),
	a.CTempID,Temperatura=isnull(a.Temperatura,''),
	a.LaboratoryID,Laboratorio=isnull(a.Laboratorio,''),
	a.DrugID,Droga=isnull(a.Droga,''),Power=isnull(a.Power,''),
	a.MUnitID,UnidadMedida=isnull(a.UnidadMedida,''),a.Units,
	a.UTypeID,TipoUnidades=isnull(a.TipoUnidades,''),
	a.DosageID,Presentacion=isnull(a.Presentacion,''),
	a.AMethID,ViaAdministracion=isnull(a.ViaAdministracion,''),
	a.CTypeID,TipoControl=isnull(a.TipoControl,''),
	a.STypeID,TipoVenta=isnull(a.TipoVenta,''),
	a.ZTypeID,Tamano=isnull(Tamaño,''),
	a.TClassID,AccionTerapeutica=isnull(AccionTerapeutica,'')
From tmp.ProdClaudia a
Left Outer Join pro.Products b On b.Troquel<>'' and
	case when convert(bigint,isnull(a.troquel,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.troquel,0))) end=b.Troquel
	and a.ProductID<>b.ProductID
Where b.ProductID is not null
GO

Select b.ProductID,b.Name,b.Detail,b.Units,
	a.ProductID,a.Name,a.Detail,a.Units,
	Troquel=case when convert(bigint,isnull(a.troquel,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.troquel,0))) end,
	Certificate=case when convert(bigint,isnull(a.Certificate,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.Certificate,0))) end,
	BarCode=case when convert(bigint,isnull(a.BarCode,0))=0 then '' 
		else convert(varchar(13),convert(bigint,isnull(a.BarCode,0))) end,
	Gtin=case when convert(bigint,isnull(a.Gtin,0))=0 then '' 
		else convert(varchar(14),convert(bigint,isnull(a.Gtin,0))) end,
	a.SNTInf,
	HTypeID=isnull(a.HTypeID,0),Comercializacion=isnull(a.Comercializacion,''),
	a.CTempID,Temperatura=isnull(a.Temperatura,''),
	a.LaboratoryID,Laboratorio=isnull(a.Laboratorio,''),
	a.DrugID,Droga=isnull(a.Droga,''),Power=isnull(a.Power,''),
	a.MUnitID,UnidadMedida=isnull(a.UnidadMedida,''),a.Units,
	a.UTypeID,TipoUnidades=isnull(a.TipoUnidades,''),
	a.DosageID,Presentacion=isnull(a.Presentacion,''),
	a.AMethID,ViaAdministracion=isnull(a.ViaAdministracion,''),
	a.CTypeID,TipoControl=isnull(a.TipoControl,''),
	a.STypeID,TipoVenta=isnull(a.TipoVenta,''),
	a.ZTypeID,Tamano=isnull(Tamaño,''),
	a.TClassID,AccionTerapeutica=isnull(AccionTerapeutica,'')
From tmp.ProdClaudia a
Left Outer Join pro.Products b On b.BarCode<>'' and
	case when convert(bigint,isnull(a.BarCode,0))=0 then '' 
		else convert(varchar(13),convert(bigint,isnull(a.BarCode,0))) end=b.BarCode
	and a.ProductID<>b.ProductID
Where b.ProductID is not null
GO

Select b.ProductID,b.Name,b.Detail,b.Units,
	a.ProductID,a.Name,a.Detail,a.Units,
	Troquel=case when convert(bigint,isnull(a.troquel,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.troquel,0))) end,
	Certificate=case when convert(bigint,isnull(a.Certificate,0))=0 then '' 
		else convert(varchar(10),convert(bigint,isnull(a.Certificate,0))) end,
	BarCode=case when convert(bigint,isnull(a.BarCode,0))=0 then '' 
		else convert(varchar(13),convert(bigint,isnull(a.BarCode,0))) end,
	Gtin=case when convert(bigint,isnull(a.Gtin,0))=0 then '' 
		else convert(varchar(14),convert(bigint,isnull(a.Gtin,0))) end,
	a.SNTInf,
	HTypeID=isnull(a.HTypeID,0),Comercializacion=isnull(a.Comercializacion,''),
	a.CTempID,Temperatura=isnull(a.Temperatura,''),
	a.LaboratoryID,Laboratorio=isnull(a.Laboratorio,''),
	a.DrugID,Droga=isnull(a.Droga,''),Power=isnull(a.Power,''),
	a.MUnitID,UnidadMedida=isnull(a.UnidadMedida,''),a.Units,
	a.UTypeID,TipoUnidades=isnull(a.TipoUnidades,''),
	a.DosageID,Presentacion=isnull(a.Presentacion,''),
	a.AMethID,ViaAdministracion=isnull(a.ViaAdministracion,''),
	a.CTypeID,TipoControl=isnull(a.TipoControl,''),
	a.STypeID,TipoVenta=isnull(a.TipoVenta,''),
	a.ZTypeID,Tamano=isnull(Tamaño,''),
	a.TClassID,AccionTerapeutica=isnull(AccionTerapeutica,'')
From tmp.ProdClaudia a
Left Outer Join pro.Products b On b.Gtin<>'' and
	case when convert(bigint,isnull(a.Gtin,0))=0 then '' 
		else convert(varchar(14),convert(bigint,isnull(a.Gtin,0))) end=b.Gtin
	and a.ProductID<>b.ProductID
Where b.ProductID is not null
GO
