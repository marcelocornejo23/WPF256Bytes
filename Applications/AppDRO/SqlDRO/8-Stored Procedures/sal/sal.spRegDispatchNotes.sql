Create Or Alter View [sal].[vDispatchNotesPen]
As
Select a.DocID,a.WorkID,a.DocLet,a.DocPto,a.DocNum,
	a.InvTypeID,a.FacTypeID,a.FacItemID,
	a.CustomerID,a.AgentID,a.StockID,a.DocDate,
	CustInvID=case when c.CustInvID>0 
		then c.CustInvID else a.CustomerID end,
	CustPayID=case when c.CustPayID>0
		then c.CustPayID else a.CustomerID end,
	c.DecPrice,c.FixPrice,c.TemplateID,
	e.AccDeuID,ConceptoID=1,a.PurchaseOrder,
	AccAcrID=case when isnull(e.AccAcrID,'')<>'' 
		then isnull(e.AccAcrID,'') else isnull(q.AccVtaID,'') end,
	f.PayTypeID,f.DaysDue,f.PayMethID,f.DaysVal,
	f.FDiscount,f.DiscountG,f.PListID,
	f.Discount1,f.Discount2,f.Discount3,f.Discount4,
	g.SPersonID,g.PerSale,g.PerPaid,
	h.DocTypeID,h.NoteDoc,h.FinPrice,
	h.InvCopies,h.InvCopDif,
	InvTypeName=isnull(b.Name,''),
	FacTypeName=isnull(c.Name,''),
	FacItemName=isnull(d.Description,''),
	CustomerName=isnull(i.Name,''),
	InvCustomerName=isnull(r.Name,''),
	InvAddress=isnull(r.AddressStreet,''),
	InvCityName=isnull(s.Name,''),
	InvProvinceName=isnull(s.ProvinceName,''),
	InvProvCode=isnull(s.ProvCode,''),
	InvPostalCode=case when isnull(r.PostalCode,'')<>'' 
		then r.PostalCode else isnull(s.PostalCode,'') end,
	InvCuit=isnull(r.Cuit,''),
	InvIvaID=isnull(r.IvaID,0),
	InvIvaName=isnull(t.Name,''),
	FCE=isnull(r.FCE,0),
	AgentName=isnull(l.name,''),
	AgentAddress=isnull(l.Address,''),
	AgentAddressNote=isnull(l.AddressNote,''),
	AgentCityID=isnull(l.CityID,0),
	AgentProvCode=isnull(l.ProvCode,''),
	AgentCityName=isnull(l.CityName,''),
	AgentPostalCode=isnull(l.PostalCode,''),
	AgentCuit=isnull(l.cuit,''),
	AgentGln=isnull(l.Gln,''),
	PayTypeName=isnull(n.Name,''),
	PayMethName=isnull(o.Name,''),
	z.ObsAdicionales1,z.ObsAdicionales2,
	z.ObsAdicionales3,z.ObsAdicionales4,
	z.ObsAdicionales5,z.ObsAdicionales6,
	NoteHeader=case when rtrim(a.PurchaseOrder)<>'' then 
		'ORDEN DE COMPRA: '+a.PurchaseOrder else '' end
	From [sal].[DispatchNotes] a
	Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
	Left Outer Join [sal].[FacTypes] c On a.FacTypeID=c.FacTypeID
	Left Outer Join [sal].[FacTypesEnt] d On a.CustomerID=d.EntityID
		and a.FacTypeID=d.FacTypeID and a.FacItemID=d.FacItemID
	Left Outer Join [sal].[FacAccounting] e On d.FacAccID=e.FacAccID
	Left Outer Join [sal].[FacCommercials] f On d.FacComID=f.FacComID
	Left Outer Join [sal].[FacCommissions] g On d.FacSalID=g.FacSalID
	Left Outer Join [sal].[FacDocuments] h On d.FacDocID=h.FacDocID
	Left Outer Join [sal].[Customers] i On a.CustomerID=i.CustomerID
	Left Outer Join [snt].[vAgents] l On a.AgentID=l.AgentID
	Left Outer Join [acc].[PaymentTypes] n On f.PayTypeID=n.PayTypeID
	Left Outer Join [acc].[PaymentMethods] o On f.PayMethID=o.PayMethID
	Left Outer Join [sal].[Customers] r On case when c.CustInvID>0 
		then c.CustInvID else a.CustomerID end=r.CustomerID	
	Left Outer Join [gen].[vCities] s On r.CityID=s.CityID
	Left Outer Join [acc].[Iva] t On r.IvaID=t.IvaID
	Left Outer Join [acc].[ParIngBrutos] q On s.ProvinceID=q.ProvinceID
	Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
	Where a.StdID=''
GO

Create Or Alter Procedure [sal].[uspGetDispatchNotesPen] 
(
	@DateIni char(8),@DateEnd char(8),
	@InvTypeID int,@CustomerID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,b.DesTyp,b.DesID,b.OrdID,
			b.Item,b.ProductID,b.BatchID,b.SerialID,b.PackID,
			ItemNote=b.Note,b.WarehID,b.SntInf,b.Quantity,
			ProductName=isnull(c.Name,''),Detail=isnull(c.Detail,''),
			UnitName=isnull(c.UnitName,''),
			c.CTempID,c.CTempNote,c.HTypeID,c.CTypeID,
			c.Certificate,c.Power,
			d.Batch,d.VtoDate,d.Troquel,d.BarCode,c.Units,
			TraceCode=isnull(e.TraceCode,''),LabelCode=isnull(e.LabelCode,''),
			PackCode=isnull(f.LabelCode,''),e.SerieLength,
			LaboratoryName=isnull(g.Name,''),DrugName=isnull(h.Name,''),
			CTempName=isnull(i.Name,''),MUnitName=isnull(j.Name,''),
			DosageName=isnull(k.Name,''),
			DosageComp=case when isnull(k.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),c.DosageID),3) else k.DosageComp end,
			DosageUnit=case when isnull(k.unitname,'')='' 
				then isnull(j.name,'') else k.unitname end,
			UnitPrice=case when b.FixPrice>=2 and a.FixPrice=b.FixPrice then b.UnitPrice 
				when isnull(x.PTope,0)>0 and x.PTope<c.PPrice then x.PTope
				when isnull(y.PTope,0)>0 and y.PTope<c.PPrice then y.PTope
				else c.PPrice end,
			Disc1=case when b.Disc1>-1 then b.Disc1	
				--fuerzo a que tome el dto del pedido
				when b.FixPrice>=2 and a.FixPrice=b.FixPrice then b.Disc1
				when isnull(x.Disc1,0)>0 then x.Disc1
				when isnull(y.Disc1,0)>0 then y.Disc1
				else case when c.HTypeID=2 
				then a.Discount3 else a.Discount1 end end,
			Disc2=case when b.Disc2>-1 then b.Disc2
				--fuerzo a que tome el dto del pedido
				when b.FixPrice>=2 and a.FixPrice=b.FixPrice then b.Disc2
				when isnull(x.Disc2,0)>0 then x.Disc2
				when isnull(y.Disc2,0)>0 then y.Disc2
				else case when c.HTypeID=2 
				then a.Discount4 else a.Discount2 end end,
			UnitPCost=case when b.FixPrice>=2 and a.FixPrice=b.FixPrice then b.UnitPCost
				else c.LastCost end,
			AverageCost=case when b.FixPrice>=2 and a.FixPrice=b.FixPrice then b.AverageCost
				else c.AverageCost end
			From [sal].[vDispatchNotesPen] a
			Left Outer Join [sal].[DispatchNotesDetail] b On a.DocID=b.DocID
			Left Outer Join [pro].[Products] c On b.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On b.BatchID=d.BatchID
			Left Outer Join [pro].[ProdSerials] e On b.SerialID=e.SerialID
			Left Outer Join [pro].[ProdPacks] f On b.PackID=f.PackID
			Left Outer Join [alf].[Laboratories] g On c.LaboratoryID=g.LaboratoryID
			Left Outer Join [alf].[Drugs] h On c.DrugID=h.DrugID
			Left Outer Join [pro].[ConservationTemps] i On c.CTempID=i.CTempID
			Left Outer Join [alf].[UnitsOfMeasurement] j On c.MUnitID=j.MUnitID
			Left Outer Join [alf].[DosageForms] k On c.DosageID=k.DosageID
			Left Outer Join [sal].[PricesCustProducts] x On a.InvTypeID=X.InvTypeID
				and a.CustomerID=x.CustomerID and b.ProductID=x.ProductID
			Left Outer Join [sal].[PricesListProducts] y On a.PListID=y.PListID
				and b.ProductID=y.ProductID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
				and b.Item is not null
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

