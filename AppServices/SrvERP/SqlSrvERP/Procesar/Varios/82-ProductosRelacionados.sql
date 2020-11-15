--Productos Relacionados 109
Select Ingreso=isnull(u.DocID,0),
	Remito=isnull(v.DocNum,0),
	Factura=isnull(r.DocNum,0),
	OK=case when (Select Top 1 ProductID From [256DRO].[sal].[InvDesProds] a
		Where a.DocID=r.DocID and a.ProductID=z.ProductID) 
		is null then '' else 'X' end,
	z.ERPProductID,y.Name,y.Detail,y.Troquel,y.BarCode,y.Gtin,
	SNTInf=y.InfAnmat,Laboratorio=isnull(x.Name,''),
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
Left Outer Join [ERPBosch].[AlfaBeta].[Laboratories] x On y.LaboratoryID=x.LaboratoryID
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
Left Outer Join (Select a.DocID,a.ProductID,row_number()
	over (partition by ProductID Order By b.FromERP,a.DocID Desc) as rn
	From [256DRO].[sal].[DispatchNotesDetail] a 
	Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.DocID=b.DocID) as w 
		On a.ProductID=w.ProductID
Left Outer Join [256DRO].[sal].[DispatchNotes] v On w.DocID=v.DocID
Left Outer Join (Select DocID,ProductID,row_number()
	over (partition by ProductID Order By DocID Desc) as rn
	From [256DRO].[pur].[ReceivingsDetail] as x) as u 
		On a.ProductID=u.ProductID
Left Outer Join (Select DocID,DisID
	From [256DRO].[sal].[InvDesProds] 
	Group By DocID,DisID) as t On v.DocID=t.DisID
Left Outer Join [256DRO].[sal].[Invoices] r On t.DocID=r.DocID
Where (w.rn=1 or w.rn is null) and (u.rn=1 or u.rn is null)
Order By y.Name,y.Detail
GO
