Create Or Alter View [sal].[vWorkOrdersPen]
As
	Select a.WorkID,a.FacTypeID,FacTypeName=isnull(e.Name,''),a.FacItemID,
		m.NoteDoc,m.RemCopies,m.RemCopDif,m.InvCopies,m.InvCopDif,m.DocTypeID,
		a.InvTypeID,InvTypeName=ISNULL(j.Name,''),b.StockID,
		a.CustomerID,CustomerName=f.name,CityName=f.CityName,Address=f.addressstreet,
			PostalCode=f.postalcode,Cuit=f.cuit,IvaName=f.ivaname,
		a.AgentID,AgentName=g.name,AgentCityID=g.CityID,
		AgentCityName=g.CityName,AgentProvCode=g.ProvCode,
		AgentAddress=g.addressstreet,AgentPostalCode=g.postalcode,
		AgentCuit=g.cuit,AgentGln=g.Gln,AgentAddressNote=g.AddressNote,
		a.Priority,a.ColdType,a.ShipTypeID,a.CarrierID,CarrierName=ISNULL(h.Name,''),
		a.DeliveryPayment,a.PrepType,a.PreDate,a.PreUser,b.DocID,
		b.Fragile,b.NotDispatch,b.LargeVolumes,b.DesTyp,b.DesID,
		c.ProductID,QtyOrd=c.Quantity,c.ExpDate,d.DecPrice,b.FixPrice,
		ProductName=i.Name,Detail=i.Detail,i.Serialized,
		d.UnitPrice,d.Disc1,d.Disc2,i.HTypeID,i.CTypeID,i.Certificate,
		CTempName=ISNULL(k.Name,''),i.CTempNote,i.CTempID,
		LaboratoryName=isnull(n.Name,''),DrugName=isnull(o.Name,'')
	From [sal].[WorkOrders] a
	Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
	Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
	Left Outer Join [sal].[OrdersDetail] d On b.DocID=d.DocID
		and c.ProductID=d.ProductID 
	Left Outer Join [sal].[FacTypes] e On a.FacTypeID=e.FacTypeID
	Left Outer Join [sal].[vCustomers] f On a.CustomerID=f.Customerid
	Left Outer Join [snt].[vAgents] g On a.AgentID=g.AgentID
	Left Outer Join [log].[Carriers] h On a.CarrierID=h.CarrierID
	Left Outer Join [pro].[Products] i On c.ProductID=i.ProductID
	Left Outer Join [sal].[InvTypes] j On a.InvTypeID=j.InvTypeID
	Left Outer Join [pro].[ConservationTemps] k On i.CTempID=k.CTempID
	Left Outer Join [sal].[FacTypesEnt] l On a.CustomerID=l.EntityID
		and a.FacTypeID=l.FacTypeID and a.FacItemID=l.FacItemID
	Left Outer Join [sal].[FacDocuments] m On l.FacDocID=m.FacDocID
	Left Outer Join [alf].[Laboratories] n On i.LaboratoryID=n.LaboratoryID
	Left Outer Join [alf].[Drugs] o On i.DrugID=o.DrugID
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
