--ALFABETA	53783
Select a.ProductID,a.Name,a.Detail,a.Troquel,a.Certificate,a.BarCode,a.Gtin,a.SNTInf,
	a.HTypeID,TipoVenta=isnull(n.Name,''),
	a.CTempID,Temperatura=isnull(b.Name,''),
	a.LaboratoryID,Laboratorio=isnull(d.Name,''),
	a.DrugID,Droga=isnull(e.Name,''),
	a.Power,a.MUnitID,UnidadMedida=isnull(f.Name,''),
	a.Units,a.UTypeID,TipoUnidades=isnull(g.Name,''),
	a.DosageID,Presentacion=isnull(h.Name,''),
	a.AMethID,ViaAdministracion=isnull(i.Name,''),
	a.CTypeID,TipoControl=isnull(j.Name,''),
	a.STypeID,TipoVenta=isnull(k.Name,''),
	a.ZTypeID,Tamaño=isnull(l.Name,''),
	a.TClassID,AccionTerapeutica=isnull(m.Name,'')
From [256DRO].[pro].[Products] a
Left Outer Join [256DRO].[pro].[ConservationTemps] b On a.CTempID=b.CTempID
Left Outer Join [256DRO].[alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] e On a.DrugID=e.DrugID
Left Outer Join [256DRO].[alf].[UnitsOfMeasurement] f On a.MUnitID=f.MUnitID
Left Outer Join [256DRO].[alf].[UnitTypes] g On a.UTypeID=g.UTypeID
Left Outer Join [256DRO].[alf].[DosageForms] h On a.DosageID=h.DosageID
Left Outer Join [256DRO].[alf].[AdministrationMethods] i On a.AMethID=i.AMethID
Left Outer Join [256DRO].[alf].[ControlTypes] j On a.CTypeID=j.CTypeID
Left Outer Join [256DRO].[alf].[SaleTypes] k On a.STypeID=k.STypeID
Left Outer Join [256DRO].[alf].[SizeTypes] l On a.ZTypeID=l.ZTypeID
Left Outer Join [256DRO].[alf].[TherapeuticClass] m On a.TClassID=m.TClassID
Left Outer Join [256DRO].[pro].[SaleTypes] n On a.HTypeID=n.HTypeID
Where a.AlfaBetaID>0
Order By a.Name,a.Detail

--NO ALFABETA EN FOX	652
Select a.ProductID,a.Name,a.Detail,a.Troquel,a.Certificate,a.BarCode,a.Gtin,a.SNTInf,
	a.HTypeID,TipoVenta=isnull(n.Name,''),
	a.CTempID,Temperatura=isnull(b.Name,''),
	a.LaboratoryID,Laboratorio=isnull(d.Name,''),
	a.DrugID,Droga=isnull(e.Name,''),
	a.Power,a.MUnitID,UnidadMedida=isnull(f.Name,''),
	a.Units,a.UTypeID,TipoUnidades=isnull(g.Name,''),
	a.DosageID,Presentacion=isnull(h.Name,''),
	a.AMethID,ViaAdministracion=isnull(i.Name,''),
	a.CTypeID,TipoControl=isnull(j.Name,''),
	a.STypeID,TipoVenta=isnull(k.Name,''),
	a.ZTypeID,Tamaño=isnull(l.Name,''),
	a.TClassID,AccionTerapeutica=isnull(m.Name,'')
From [256DRO].[pro].[Products] a
Left Outer Join [256DRO].[pro].[ConservationTemps] b On a.CTempID=b.CTempID
Left Outer Join [256DRO].[alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] e On a.DrugID=e.DrugID
Left Outer Join [256DRO].[alf].[UnitsOfMeasurement] f On a.MUnitID=f.MUnitID
Left Outer Join [256DRO].[alf].[UnitTypes] g On a.UTypeID=g.UTypeID
Left Outer Join [256DRO].[alf].[DosageForms] h On a.DosageID=h.DosageID
Left Outer Join [256DRO].[alf].[AdministrationMethods] i On a.AMethID=i.AMethID
Left Outer Join [256DRO].[alf].[ControlTypes] j On a.CTypeID=j.CTypeID
Left Outer Join [256DRO].[alf].[SaleTypes] k On a.STypeID=k.STypeID
Left Outer Join [256DRO].[alf].[SizeTypes] l On a.ZTypeID=l.ZTypeID
Left Outer Join [256DRO].[alf].[TherapeuticClass] m On a.TClassID=m.TClassID
Left Outer Join [256DRO].[pro].[SaleTypes] n On a.HTypeID=n.HTypeID
Where a.AlfaBetaID=0
Order By a.Name,a.Detail

--NO ALFABETA EN CLIPPER	890
Select a.ProductID,w.ProdDesc,LaboratoryID=case when x.LaboratoryID is null then 0 else w.LaboratoryID end,
	LaboratoryName=case when rtrim(w.LaboratoryName)='' then isnull(x.Name,'') else w.LaboratoryName end,
	DrugID=case when y.DrugID is null then 0 else w.DrugID end,
	DrugName=case when rtrim(w.DrugName)='' then isnull(y.Name,'') else w.DrugName end
From [256DRO].[sal].[InvDesProds] a
Left Outer Join (Select x.ProductID,x.ProdDesc,x.LaboratoryID,x.LaboratoryName,x.DrugID,x.DrugName,row_number()
	Over (Partition by x.ProductID Order By x.ProductID,x.LaboratoryID Desc,x.LaboratoryName Desc,x.DrugID Desc,x.DrugName Desc,x.ProdDesc) as rn
	From [256DRO].[sal].[InvDesProds] x) as w On a.ProductID=w.ProductID and w.rn=1
Left Outer Join [256DRO].[alf].[Laboratories] x On w.LaboratoryID=x.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] y On w.DrugID=y.DrugID
Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.AlfaBetaID
Where z.ProductID is null 
	and substring(a.ProdDesc,1,1)<>'-' 
Group By a.ProductID,w.ProdDesc,w.LaboratoryID,w.LaboratoryName,x.LaboratoryID,x.Name,w.DrugID,w.DrugName,y.DrugID,y.Name
Order By a.ProductID

--FOX RELACIONADOS CON ALFABETA	104
Select FoxID=z.ERPProductID,FoxName=y.Name,FoxDetail=y.Detail,
	a.ProductID,a.Name,a.Detail,a.Troquel,a.Certificate,a.BarCode,a.Gtin,a.SNTInf,
	a.HTypeID,TipoVenta=isnull(n.Name,''),
	a.CTempID,Temperatura=isnull(b.Name,''),
	a.LaboratoryID,Laboratorio=isnull(d.Name,''),
	a.DrugID,Droga=isnull(e.Name,''),
	a.Power,a.MUnitID,UnidadMedida=isnull(f.Name,''),
	a.Units,a.UTypeID,TipoUnidades=isnull(g.Name,''),
	a.DosageID,Presentacion=isnull(h.Name,''),
	a.AMethID,ViaAdministracion=isnull(i.Name,''),
	a.CTypeID,TipoControl=isnull(j.Name,''),
	a.STypeID,TipoVenta=isnull(k.Name,''),
	a.ZTypeID,Tamaño=isnull(l.Name,''),
	a.TClassID,AccionTerapeutica=isnull(m.Name,'')
From [256SRV].[erp].[Products] z 
Left Outer Join [ERPBosch].[Products].[Products] y On z.ERPProductID=y.ProductID
Left Outer Join [256DRO].[pro].[Products] a On z.ProductID=a.ProductID
Left Outer Join [256DRO].[pro].[ConservationTemps] b On a.CTempID=b.CTempID
Left Outer Join [256DRO].[alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] e On a.DrugID=e.DrugID
Left Outer Join [256DRO].[alf].[UnitsOfMeasurement] f On a.MUnitID=f.MUnitID
Left Outer Join [256DRO].[alf].[UnitTypes] g On a.UTypeID=g.UTypeID
Left Outer Join [256DRO].[alf].[DosageForms] h On a.DosageID=h.DosageID
Left Outer Join [256DRO].[alf].[AdministrationMethods] i On a.AMethID=i.AMethID
Left Outer Join [256DRO].[alf].[ControlTypes] j On a.CTypeID=j.CTypeID
Left Outer Join [256DRO].[alf].[SaleTypes] k On a.STypeID=k.STypeID
Left Outer Join [256DRO].[alf].[SizeTypes] l On a.ZTypeID=l.ZTypeID
Left Outer Join [256DRO].[alf].[TherapeuticClass] m On a.TClassID=m.TClassID
Left Outer Join [256DRO].[pro].[SaleTypes] n On a.HTypeID=n.HTypeID
Order By a.Name,a.Detail

--LABORATORIOS CLIPPER 86
Select LaboratoryID=case when x.LaboratoryID is null then 0 else w.LaboratoryID end,
	LaboratoryName=case when rtrim(w.LaboratoryName)='' then isnull(x.Name,'') else w.LaboratoryName end
From [256DRO].[sal].[InvDesProds] a
Left Outer Join (Select x.ProductID,x.ProdDesc,x.LaboratoryID,x.LaboratoryName,x.DrugID,x.DrugName,row_number()
	Over (Partition by x.ProductID Order By x.ProductID,x.LaboratoryID Desc,x.LaboratoryName Desc,x.DrugID Desc,x.DrugName Desc,x.ProdDesc) as rn
	From [256DRO].[sal].[InvDesProds] x) as w On a.ProductID=w.ProductID and w.rn=1
Left Outer Join [256DRO].[alf].[Laboratories] x On w.LaboratoryID=x.LaboratoryID
Left Outer Join [256DRO].[alf].[Drugs] y On w.DrugID=y.DrugID
Left Outer Join [256DRO].[pro].[Products] z On a.ProductID=z.AlfaBetaID
Where z.ProductID is null 
	and substring(a.ProdDesc,1,1)<>'-' 
Group By w.LaboratoryID,w.LaboratoryName,x.LaboratoryID,x.Name
