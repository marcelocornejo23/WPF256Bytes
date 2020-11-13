--ALFABETA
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

--NO ALFABETA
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