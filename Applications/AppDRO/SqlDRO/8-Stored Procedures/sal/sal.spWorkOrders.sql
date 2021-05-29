Create Or Alter View [sal].[vWorkOrders]
As
Select a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
	a.UpdUser,a.PreUser,a.PreDate,a.PrepType,
	a.Priority,a.ColdType,a.ShipTypeID,
	a.CustomerID,a.AgentID,a.CarrierID,
	c.StockID,StockName=isnull(p.Name,''),
	CustInvID=case when c.CustInvID>0 
		then c.CustInvID else a.CustomerID end,
	CustPayID=case when c.CustPayID>0
		then c.CustPayID else a.CustomerID end,
	c.DecPrice,c.FixPrice,c.TemplateID,
	e.AccDeuID,e.AccAcrID,e.ConceptoID,
	f.PayTypeID,f.DaysDue,f.PayMethID,f.DaysVal,
	f.FDiscount,f.DiscountG,f.PListID,
	f.Discount1,f.Discount2,f.Discount3,f.Discount4,
	g.SPersonID,g.PerSale,g.PerPaid,
	h.DocTypeID,h.NoteDoc,h.FinPrice,
	h.RemCopies,h.RemCopDif,h.InvCopies,h.InvCopDif,
	InvTypeName=isnull(b.Name,''),
	FacTypeName=isnull(c.Name,''),
	FacItemName=isnull(d.Description,''),
	CustomerName=isnull(i.Name,''),
	CustAddress=isnull(i.AddressStreet,''),
	CustCityName=isnull(j.Name,''),
	CustProvCode=isnull(j.ProvCode,''),
	CustPostalCode=case when isnull(i.PostalCode,'')<>'' 
		then i.PostalCode else isnull(j.PostalCode,'') end,
	CustCuit=isnull(i.Cuit,''),
	CustIvaName=isnull(k.Name,''),
	AgentName=isnull(l.name,''),
	AgentAddress=isnull(l.AddressStreet,''),
	AgentAddressNote=isnull(l.AddressNote,''),
	AgentCityID=isnull(l.CityID,0),
	AgentProvCode=isnull(l.ProvCode,''),
	AgentCityName=isnull(l.CityName,''),
	AgentPostalCode=isnull(l.PostalCode,''),
	AgentCuit=isnull(l.cuit,''),
	AgentGln=isnull(l.Gln,''),
	CarrierName=isnull(m.Name,''),
	PayTypeName=isnull(n.Name,''),
	PayMethName=isnull(o.Name,'')
	From [sal].[WorkOrders] a
	Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
	Left Outer Join [sal].[FacTypes] c On a.FacTypeID=c.FacTypeID
	Left Outer Join [sal].[FacTypesEnt] d On a.CustomerID=d.EntityID
		and a.FacTypeID=d.FacTypeID and a.FacItemID=d.FacItemID
	Left Outer Join [sal].[FacAccounting] e On d.FacAccID=e.FacAccID
	Left Outer Join [sal].[FacCommercials] f On d.FacComID=f.FacComID
	Left Outer Join [sal].[FacCommissions] g On d.FacSalID=g.FacSalID
	Left Outer Join [sal].[FacDocuments] h On d.FacDocID=h.FacDocID
	Left Outer Join [sal].[Customers] i On a.CustomerID=i.CustomerID
	Left Outer Join [gen].[vCities] j On i.CityID=j.CityID
	Left Outer Join [acc].[Iva] k On i.IvaID=k.IvaID
	Left Outer Join [snt].[vAgents] l On a.AgentID=l.AgentID
	Left Outer Join [log].[Carriers] m On a.CarrierID=m.CarrierID
	Left Outer Join [acc].[PaymentTypes] n On f.PayTypeID=n.PayTypeID
	Left Outer Join [acc].[PaymentMethods] o On f.PayMethID=o.PayMethID
	Left Outer Join [sto].[Stocks] p On c.StockID=p.StockID
GO

Create Or Alter View [sal].[vWorkOrdersPen]
As
	Select a.WorkID,a.InvTypeID,a.InvTypeName,
		a.FacTypeID,a.FacTypeName,
		a.FacItemID,a.FacItemName,
		a.StockID,a.StockName,a.CustInvID,a.CustPayID,
		a.DecPrice,a.FixPrice,a.TemplateID,
		a.PreUser,a.PreDate,a.PrepType,
		a.Priority,a.ColdType,a.ShipTypeID,
		a.CustomerID,a.CustomerName,a.CustAddress,a.CustCityName,
		a.CustPostalCode,a.CustProvCode,a.CustCuit,a.CustIvaName,
		a.AgentID,a.AgentName,a.AgentAddress,a.AgentAddressNote,
		a.AgentCityID,a.AgentCityName,a.AgentProvCode,
		a.AgentPostalCode,a.AgentGln,a.AgentCuit,
		a.CarrierID,a.CarrierName,
		a.AccDeuID,a.AccAcrID,a.ConceptoID,
		a.PayTypeID,a.PayTypeName,a.DaysDue,
		a.PayMethID,a.PayMethName,a.DaysVal,
		a.DiscountG,a.FDiscount,
		a.SPersonID,a.PerSale,a.PerPaid,
		a.DocTypeID,a.NoteDoc,a.FinPrice,
		a.RemCopies,a.RemCopDif,a.InvCopies,a.InvCopDif,
		b.DocID,b.DesTyp,b.DesID,b.PurchaseOrder,b.ShipNote,
		b.DeliveryPayment,b.Fragile,b.LargeVolumes,
		c.ProductID,c.ExpDate,c.Quantity,
		ProdNote=d.Note,d.Item,e.Serialized,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		e.CTempID,e.CTempNote,e.HTypeID,e.CTypeID,e.Certificate,
		LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
		CTempName=isnull(i.Name,''),
		--fixprice=3 fija el precio en el pedido
		--htypeid=1 etico, 2 hospitalario 3 institucional
		UnitPrice=case when a.FixPrice=3 then d.UnitPrice 
			when isnull(x.PTope,0)>0 and x.PTope<e.PPrice then x.PTope
			when isnull(y.PTope,0)>0 and y.PTope<e.PPrice then y.PTope
			else e.PPrice end,
		Disc1=case when a.FixPrice=3 then d.Disc1
			when isnull(x.Disc1,0)>0 then x.Disc1
			when isnull(y.Disc1,0)>0 then y.Disc1
			else case when e.HTypeID=2 
			then a.Discount3 else a.Discount1 end end,
		Disc2=case when a.FixPrice=3 then d.Disc2
			when isnull(x.Disc2,0)>0 then x.Disc2
			when isnull(y.Disc2,0)>0 then y.Disc2
			else case when e.HTypeID=2 
			then a.Discount4 else a.Discount2 end end,
		UnitPCost=case when a.FixPrice=3 then d.UnitPCost
			else e.LastCost end,
		AverageCost=case when a.FixPrice=3 then d.AverageCost
			else e.AverageCost end
		From [sal].[vWorkOrders] a
		Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
		Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
		Left Outer Join [sal].[OrdersDetail] d On b.DocID=d.DocID
			and c.ProductID=d.ProductID 
		Left Outer Join [pro].[Products] e On c.ProductID=e.ProductID
		Left Outer Join [alf].[Laboratories] f On e.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On e.DrugID=g.DrugID
		Left Outer Join [pro].[ConservationTemps] i On e.CTempID=i.CTempID
		Left Outer Join [sal].[ProductsPricesEsp] x On a.InvTypeID=X.InvTypeID
			and a.CustomerID=x.CustomerID and c.ProductID=x.ProductID
		Left Outer Join [sal].[ProductsPricesLis] y On a.PListID=y.PListID
			and c.ProductID=y.ProductID
		Where a.UpdUser=''
GO

Create Or Alter Procedure [sal].[uspGetWorkOrders] 
(
	@WorkID int,
	@InvTypeID int,@CustomerID int,
	@AgentID int,@CarrierID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top 1 @AgentID=AgentID From [sal].[WorkOrders] 
			Where ((@WorkID=0 OR WorkID=@WorkID)
				and (@InvTypeID=0 Or InvTypeID=@InvTypeID)
				and (@CustomerID=0 Or CustomerID=@CustomerID)
				and (@AgentID=0 Or AgentID=@AgentID)
				and (@CarrierID=0 Or CarrierID=@CarrierID))
			and UpdUser='' Order By Priority,CreDate
		Select * From [sal].[vWorkOrdersPen]
			Where AgentID=@AgentID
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

--exec [sal].[uspGetWorkOrders] 0,0,0,0,0,'marcelo'
--exec [sal].[uspGetWorkOrders] 44574,0,0,0,0,'marcelo'
--exec [sal].[uspGetWorkOrders] 0,0,1676,0,0,'marcelo'


Create Or Alter Procedure [sal].[uspGetWorkOrdersPro] 
(
	@WorkID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @WarehID int=7	-- deposito distribucion
	Begin Try
		Select PackID=0,LabelPack='',d.Active,
			e.StockID,StockName=IsNull(f.Name,''),
			WarehID=@WarehID,WarehName=IsNull(g.Name,''),
			c.ProductID,ProductName=IsNull(d.Name,''),Detail=IsNull(d.Detail,''),
			e.BatchID,Batch=IsNull(e.Batch,''),VtoDate=IsNull(e.ExpDate,'0101')+'01',
			BarCode=IsNull(d.BarCode,''),Troquel=IsNull(d.Troquel,''),
			Gtin=IsNull(d.Gtin,''),d.SNTInf,Serialized=0,d.Labelled,
			SerialID=0,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,Quantity=sum(c.Quantity)
			From [sal].[WorkOrders] a
			Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
			Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
			Left Outer Join [pro].[Products] d On c.ProductID=d.ProductID
			Left Outer Join [sto].[ProductBatchs] e On b.StockID=e.StockID
				and c.ProductID=e.ProductID and c.ExpDate=e.ExpDate
				and c.Quantity<=e.WStoMan
			Left Outer Join [sto].[Stocks] f On e.StockID=f.StockID
			Left Outer Join [sto].[Warehouses] g On g.WarehID=@WarehID
			Where a.WorkID=@WorkID and d.Serialized=0
				and e.ProductID is not null
			Group By e.StockID,c.ProductID,d.Active,e.BatchID,e.Batch,e.ExpDate,
				d.Name,d.Detail,d.Troquel,d.BarCode,d.Gtin,d.SNTInf,d.Labelled,
				f.Name,g.Name
		Union
		Select PackID=0,LabelPack='',e.Active,
			z.StockID,z.StockName,z.WarehID,z.WarehName,
			z.ProductID,z.ProductName,z.Detail,
			e.BatchID,Batch=e.BatchName,e.VtoDate,
			z.BarCode,z.Troquel,z.Gtin,z.SNTInf,Serialized=1,z.Labelled,
			e.SerialID,e.TraceCode,e.LabelCode,e.SerieLength,
			e.UnitItem,Quantity=e.UnitItem
			From (
			Select b.StockID,StockName=IsNull(f.Name,''),
				g.WarehID,WarehName=IsNull(g.Name,''),
				c.ProductID,ProductName=IsNull(d.Name,''),Detail=IsNull(d.Detail,''),
				BarCode=IsNull(d.BarCode,''),Troquel=IsNull(d.Troquel,''),
				Gtin=IsNull(d.Gtin,''),d.SNTInf,Serialized=1,d.Labelled,
				QtyOrd=sum(c.Quantity),c.ExpDate
				From [sal].[WorkOrders] a
				Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
				Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
				Left Outer Join [pro].[Products] d On c.ProductID=d.ProductID
				Left Outer Join [sto].[Stocks] f On b.StockID=f.StockID
				Left Outer Join [sto].[Warehouses] g On g.WarehID=@WarehID
				Where a.WorkID=@WorkID and d.Serialized=1
				Group By b.StockID,c.ProductID,
					d.Name,d.Detail,d.Troquel,d.BarCode,d.Gtin,d.SNTInf,d.Labelled,
					f.Name,g.WareHID,g.Name,c.ExpDate) z
				Left Outer Join (Select ProductID,BatchID,StockID,WarehID,
						SerialID,Active,TraceCode,LabelCode,BatchName,VtoDate,
						ExpDate=substring(convert(nvarchar(MAX),VtoDate,12),1,4),
						SerieLength,UnitItem,row_number() over(partition by ProductID
						Order By ProductID,BatchID) as rn
						From [pro].[vProdSerials] 
						Group By ProductID,BatchID,StockID,WarehID,SerialID,
							BatchName,VtoDate,Active,TraceCode,LabelCode,
							SerieLength,UnitItem) as e
					On z.StockID=e.StockID and z.ProductID=e.ProductID 
						and z.ExpDate=e.ExpDate	and e.WareHID=@WarehID
						and e.rn<=z.QtyOrd
				Where e.SerialID is not null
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
