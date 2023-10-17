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
	e.AccDeuID,ConceptoID=1,
	AccAcrID=case when isnull(e.AccAcrID,'')<>'' 
		then isnull(e.AccAcrID,'') else isnull(q.AccVtaID,'') end,
	f.PayTypeID,f.DaysDue,f.PayMethID,f.DaysVal,
	f.FDiscount,f.DiscountG,f.PListID,
	f.Discount1,f.Discount2,f.Discount3,f.Discount4,
	g.SPersonID,g.PerSale,g.PerPaid,
	h.DocTypeID,h.NoteDoc,h.FinPrice,h.DocFormID,
	h.RemCopies,h.RemCopDif,h.InvCopies,h.InvCopDif,
	InvTypeName=isnull(b.Name,''),
	FacTypeName=isnull(c.Name,''),
	FacItemName=isnull(d.Description,''),
	CustomerName=isnull(i.Name,''),
	CustAddress=isnull(i.AddressStreet,''),
	CustCityName=isnull(j.Name,''),
	CustProvinceName=isnull(j.ProvinceName,''),
	CustProvCode=isnull(j.ProvCode,''),
	CustPostalCode=case when isnull(i.PostalCode,'')<>'' 
		then i.PostalCode else isnull(j.PostalCode,'') end,
	CustCuit=isnull(i.Cuit,''),
	CustIvaID=isnull(i.IvaID,0),
	CustIvaName=isnull(k.Name,''),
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
	CarrierName=isnull(m.Name,''),
	PayTypeName=isnull(n.Name,''),
	PayMethName=isnull(o.Name,''),
	RemObsAdicionales1='',RemObsAdicionales2='',
	RemObsAdicionales3='',RemObsAdicionales4=z.ObsAdicionales4,
	InvObsAdicionales1=z.ObsAdicionales1,InvObsAdicionales2=z.ObsAdicionales2,
	InvObsAdicionales3=z.ObsAdicionales3,InvObsAdicionales4=z.ObsAdicionales4,
	InvObsAdicionales5=z.ObsAdicionales5,InvObsAdicionales6=z.ObsAdicionales6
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
	Left Outer Join [acc].[ParIngBrutos] q On j.ProvinceID=q.ProvinceID
	Left Outer Join [sal].[Customers] r On case when c.CustInvID>0 
		then c.CustInvID else a.CustomerID end=r.CustomerID
	Left Outer Join [gen].[vCities] s On r.CityID=s.CityID
	Left Outer Join [acc].[Iva] t On r.IvaID=t.IvaID
	Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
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
		a.CustPostalCode,a.CustProvCode,a.CustProvinceName,
		a.CustCuit,a.CustIvaID,a.CustIvaName,
		a.InvCustomerName,a.InvAddress,a.InvCityName,
		a.InvPostalCode,a.InvProvCode,a.InvProvinceName,
		a.InvCuit,a.InvIvaID,a.InvIvaName,a.FCE,
		a.AgentID,a.AgentName,a.AgentAddress,a.AgentAddressNote,
		a.AgentCityID,a.AgentCityName,a.AgentProvCode,
		a.AgentPostalCode,a.AgentGln,a.AgentCuit,
		a.CarrierID,a.CarrierName,
		a.AccDeuID,a.AccAcrID,a.ConceptoID,
		a.PayTypeID,a.PayTypeName,a.DaysDue,
		a.PayMethID,a.PayMethName,a.DaysVal,
		a.DiscountG,a.FDiscount,
		a.SPersonID,a.PerSale,a.PerPaid,
		a.DocTypeID,a.NoteDoc,a.FinPrice,a.DocFormID,
		a.RemCopies,a.RemCopDif,a.InvCopies,a.InvCopDif,
		a.RemObsAdicionales1,a.RemObsAdicionales2,
		a.RemObsAdicionales3,a.RemObsAdicionales4,
		a.InvObsAdicionales1,a.InvObsAdicionales2,
		a.InvObsAdicionales3,a.InvObsAdicionales4,
		a.InvObsAdicionales5,a.InvObsAdicionales6,
		OrdObsAdicionales1='',OrdObsAdicionales2='',
		OrdObsAdicionales3='',OrdObsAdicionales4='',
		b.DocID,b.DesTyp,b.DesID,b.DisNum,
		b.PurchaseOrder,b.ShipNote,
		b.DeliveryPayment,b.Fragile,b.LargeVolumes,b.Note,
		NoteHeader=case when rtrim(b.PurchaseOrder)<>'' then 
			'ORDEN DE COMPRA: '+b.PurchaseOrder else '' end,
		NoteFooter='',
		c.ProductID,c.ExpDate,c.Quantity,
		ItemNote=d.Note,d.Item,e.Serialized,e.Units,e.Power,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		UnitName=isnull(e.UnitName,''),
		e.CTempID,e.CTempNote,e.HTypeID,e.CTypeID,e.Certificate,
		LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
		CTempName=isnull(h.Name,''),MUnitName=isnull(i.Name,''),
		DosageName=isnull(j.Name,''),
		DosageUnit=case when isnull(j.unitname,'')='' 
			then isnull(j.name,'') else j.unitname end,
		--fixprice=3 fija el precio en el pedido
		--htypeid=1 etico, 2 hospitalario 3 institucional
		UnitPrice=case when a.FixPrice=3 then d.UnitPrice 
			when isnull(x.PTope,0)>0 and x.PTope<e.PPrice then x.PTope
			when isnull(y.PTope,0)>0 and y.PTope<e.PPrice then y.PTope
			else e.PPrice end,
		Disc1=case when d.Disc1>-1 then d.Disc1	
			--fuerzo a que tome el dto del pedido
			when a.FixPrice=3 then d.Disc1
			when isnull(x.Disc1,0)>0 then x.Disc1
			when isnull(y.Disc1,0)>0 then y.Disc1
			else case when e.HTypeID=2 
			then a.Discount3 else a.Discount1 end end,
		Disc2=case when d.Disc2>-1 then d.Disc2
			--fuerzo a que tome el dto del pedido
			when a.FixPrice=3 then d.Disc2
			when isnull(x.Disc2,0)>0 then x.Disc2
			when isnull(y.Disc2,0)>0 then y.Disc2
			else case when e.HTypeID=2 
			then a.Discount4 else a.Discount2 end end,
		UnitPCost=case when a.FixPrice=3 then d.UnitPCost
			else e.LastCost end,
		AverageCost=case when a.FixPrice=3 then d.AverageCost
			else e.AverageCost end,
		d.PriceUnit
		From [sal].[vWorkOrders] a
		Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
		Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
		Left Outer Join [sal].[OrdersDetail] d On b.DocID=d.DocID
			and c.ProductID=d.ProductID 
		Left Outer Join [pro].[Products] e On c.ProductID=e.ProductID
		Left Outer Join [alf].[Laboratories] f On e.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On e.DrugID=g.DrugID
		Left Outer Join [pro].[ConservationTemps] h On e.CTempID=h.CTempID
		Left Outer Join [alf].[UnitsOfMeasurement] i On e.MUnitID=i.MUnitID
		Left Outer Join [alf].[DosageForms] j On e.DosageID=j.DosageID
		Left Outer Join [sal].[PricesCustProducts] x On a.InvTypeID=X.InvTypeID
			and a.CustomerID=x.CustomerID and c.ProductID=x.ProductID
		Left Outer Join [sal].[PricesListProducts] y On a.PListID=y.PListID
			and c.ProductID=y.ProductID
		Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
		Where a.UpdUser=''
			and case when z.StopFacturas=1 
				and (a.DocTypeID=11 or a.DocTypeID=12) then 0 else 1 end=1
			and (a.PrepType=2 or a.PreUser<>'')
			and c.DocID is not null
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
		Select Top 1 @AgentID=a.AgentID 
			From [sal].[WorkOrders] a
			Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
			Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
			Where ((@WorkID=0 OR a.WorkID=@WorkID)
				and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
				and (@CustomerID=0 Or a.CustomerID=@CustomerID)
				and (@AgentID=0 Or a.AgentID=@AgentID)
				and (@CarrierID=0 Or a.CarrierID=@CarrierID))
			and a.UpdUser=''
			and (a.PrepType=2 or a.PreUser<>'')
			and c.DocID is not null
			Group By a.AgentID,a.Priority,a.CreDate
			Order By a.Priority,a.CreDate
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

Create Or Alter Procedure [sal].[uspGetWorkOrderChk] 
(
	@WorkID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.WorkID,a.PrnUser,a.PrnDate,a.PreUser,a.PrepType,a.UpdUser,a.UpdDate,
			Orders=count(b.DocID) 
			From [sal].[WorkOrders] a
			Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID
				and b.StdID=''
			Where a.WorkID=@WorkID
			Group By a.WorkID,a.PrnUser,a.PrnDate,a.PreUser,a.PrepType,a.UpdUser,a.UpdDate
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
	Declare @WStoManID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan')	--DISTRIBUCION
	Begin Try
		Select PackID=0,LabelPack='',d.Active,
			e.StockID,StockName=IsNull(f.Name,''),
			WarehID=@WStoManID,WarehName=IsNull(g.Name,''),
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
			Left Outer Join [sto].[Warehouses] g On g.WarehID=@WStoManID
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
				Left Outer Join [sto].[Warehouses] g On g.WarehID=@WStoManID
				Where a.WorkID=@WorkID and d.Serialized=1
				Group By b.StockID,c.ProductID,
					d.Name,d.Detail,d.Troquel,d.BarCode,d.Gtin,d.SNTInf,d.Labelled,
					f.Name,g.WareHID,g.Name,c.ExpDate) z
				Left Outer Join (Select ProductID,BatchID,StockID,WarehID,
						SerialID,Active,TraceCode,LabelCode,BatchName,VtoDate,
						ExpDate=substring(convert(nvarchar(MAX),VtoDate,12),1,4),
						SerieLength,UnitItem,row_number() over(partition by ProductID
						Order By ProductID,BatchID) as rn
						From [pro].[vProdSerials] Where Active=1
						Group By ProductID,BatchID,StockID,WarehID,SerialID,
							BatchName,VtoDate,Active,TraceCode,LabelCode,
							SerieLength,UnitItem) as e
					On z.StockID=e.StockID and z.ProductID=e.ProductID 
						and z.ExpDate=e.ExpDate	and e.WareHID=@WStoManID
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

Create or Alter Procedure [sal].[uspUpdWorkOrdersDis]
(
	@XmlPath varchar(250),@XmlPathDetail varchar(250),
	@XmlCollection nvarchar(max),@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc

			--HABILITAR CUANDO SE FACTURE EN DEPOSITO--------------------
			--Declare @DocPto int,@DocNum int,@DocQty int,
			--	@Cai char(14),@CaiExp date,
			--	@DocDate smalldatetime=getdate()
			--Select Top 1 @DocPto=DocPto,@DocQty=count(DocID)	
			--	From OpenXml (@iDoc,@XmlPath,2)	
			--	With (DocPto int,DocID int)
			--	Group By DocPto
			--Select @DocNum=DocNum,@Cai=Cai,@CaiExp=CaiExp 
			--	From [gen].[DocNums] Where DocTyp='RV' and DocPto=@DocPto
			--Update [gen].[DocNums] Set DocNum=DocNum+@DocQty,
			--	UpdUser=@UserLog,UpdDate=getdate()
			--	Where DocTyp='RV' and DocPto=@DocPto
			--------------------------------------------------------------

			--DESHABILITAR CUANDO SE FACTURE EN DEPOSITO------------------
			Declare @DocPto int=2,@DocNum int,@DocQty int=1,@WorkID int,
				@Cai char(14),@CaiExp date,@DocDate smalldatetime
			Select Top 1 @DocNum=a.DisNum,@Cai=b.Cai,@CaiExp=b.CaiExp,
				@DocDate=a.DisDate,@WorkID=a.workid
				From [sal].[Orders] a
				Left Outer Join [gen].[DocNums] b On b.DocTyp='RV' 
					and b.DocPto=@DocPto
				Where a.WorkID=(Select Top 1 WorkID 
					From OpenXml (@iDoc,@XmlPath,2) With (WorkID int))
			--------------------------------------------------------------

			Insert Into [sal].[DispatchNotes]
				(InvTypeID,FacTypeID,FacItemID,DocTypeID,DocPto,DocNum,Trans,
					DocDate,WorkID,StockID,CustomerID,CustInvID,CustPayID,
					AgentID,SPersonID,PayTypeID,DaysDue,PayMethID,DaysVal,
					FDiscount,DiscountG,FixPrice,DecPrice,TemplateID,
					PurchaseOrder,Copies,Cai,CaiExp,Note,CreUser)
				Select x.InvTypeID,x.FacTypeID,x.FacItemID,x.DocTypeID,
					x.DocPto,@DocNum+x.DocID-1,0,
					@DocDate,x.WorkID,x.StockID,x.CustomerID,x.CustInvID,x.CustPayID,
					x.AgentID,x.SPersonID,x.PayTypeID,x.DaysDue,x.PayMethID,x.DaysVal,
					x.FDiscount,x.DiscountG,x.FixPrice,x.DecPrice,x.TemplateID,
					x.PurchaseOrder,x.Copies,x.Cai,x.CaiExp,x.Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)	
					With (DocID int,DocPto int,WorkID int,StockID int,
						InvTypeID int,FacTypeID int,FacItemID int,
						CustomerID int,CustInvID int,CustPayID int,
						AgentID int,SPersonID int,PayTypeID int,
						DaysDue int,PayMethID int,DaysVal int,
						FDiscount bit,DiscountG money,FixPrice int,
						DecPrice int,TemplateID int,DocTypeID int,
						PurchaseOrder varchar(20),Copies int,
						Cai char(14),CaiExp date,Note varchar(250)) x
					Left Outer Join [sal].[DispatchNotes] y On y.DocPto=@DocPto
						and y.DocNum=@DocNum+x.DocID-1
					Where y.DocID is null

			Insert Into [sal].[DispatchNotesDetail]
				(DocID,OrdID,DesTyp,DesID,Item,PackID,ProductID,BatchID,
					SerialID,WarehID,UnitPrice,Disc1,Disc2,DecPrice,PriceUnit,
					FixPrice,UnitPCost,AverageCost,Quantity,SNTInf,Note)
				Select y.DocID,x.OrdID,x.DesTyp,x.DesID,x.Item,x.PackID,
					x.ProductID,x.BatchID,x.SerialID,x.WarehID,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.PriceUnit,x.FixPrice,x.UnitPCost,
					x.AverageCost,x.Quantity,x.SNTInf,x.Note
					From OpenXml (@iDoc,@XmlPathDetail,2)	
					With (DocID int,OrdID int,DesTyp char(2),DesID int,
						Item int,PackID int,ProductID int,BatchID int,
						SerialID int,WarehID int,UnitPrice money,
						Disc1 decimal(12,7),Disc2 decimal(9,2),
						DecPrice int,PriceUnit bit,
						FixPrice bit,UnitPCost money,AverageCost money,
						Quantity int,SNTInf bit,Note varchar(250)) x
					Left Outer Join [sal].[DispatchNotes] y On y.DocPto=@DocPto
						and y.DocNum=@DocNum+x.DocID-1
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc

			Update [sal].[DispatchNotes] set Workid=@WorkID
				Where DocPto=@DocPto and DocNum=@DocNum

			Update [sal].[DispatchNotes] Set AgentID=z.AgentID
				From [sal].[DispatchNotes] y,
				(Select DocID=a.DocID,AgentID=b.AgentID
					From [sal].[DispatchNotes] a
					Left Outer Join [sal].[WorkOrders] b On a.WorkID=b.WorkID
					Where a.DocPto=@DocPto and a.DocNum=@DocNum
						and a.WorkID>0 and b.WorkID is not null
						and a.AgentID<>b.AgentID) z
				Where y.DocID=z.DocID

			Update [sal].[WorkOrders]
				Set UpdDate=getdate(),UpdUser=@UserLog
				Where WorkID=@WorkID and UpdUser=''

			Select a.DocID,a.DocDate,a.DocNum,a.Cai,a.CaiExp
				From [sal].[DispatchNotes] a
				Where a.DocPto=@DocPto and 
					a.DocNum>=@DocNum and a.DocNum<@DocNum+@DocQty

		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sal].[uspUpdWorkOrdersInv]
(
	@XmlPath varchar(250),@XmlPathDetail varchar(250),
	@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
	@XmlCollection nvarchar(max),@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc

			Insert Into [gen].[Documents]
				(Doc,CbteTipo,EntityID,YDocDate)
				Select DocFull,CbteTipo,EntityID=0,
					YDocDate=substring(str(year(DocDate)),3,2)
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocFull char(16),CbteTipo int,DocDate datetime)

			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,CreUser)
				Select x.DocDate,x.EntDesc,SubDiaID=3,z.DocID,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
					With (DocFull char(16),CbteTipo int,DocDate datetime,
						EntDesc varchar(100)) x
				Left Outer Join [gen].[Documents] z On x.DocFull=z.Doc
					and x.CbteTipo=z.CbteTipo and z.EntityID=0

			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select y.EntryID,x.AccountID,x.IsDebit,x.Amount
				From OpenXml (@iDoc,@XmlPathEntry,2) 
					With (DocFull char(16),CbteTipo int,IsDebit bit,
						AccountID char(7),Amount money) x
				Left Outer Join [gen].[Documents] z On x.DocFull=z.Doc
					and x.CbteTipo=z.CbteTipo and z.EntityID=0
				Left Outer Join [acc].[Entries] y On z.DocID=y.DocID

			Insert Into [acc].[TaxBook]
				(DocID,TaxID,Tasa,Coeficiente,AmountGrav,AmountTax)
				Select z.DocID,x.TaxID,x.Tasa,x.Coeficiente,
					x.AmountGrav,x.AmountTax
				From OpenXml (@iDoc,@XmlPathTaxes,2) 
					With (DocFull char(16),CbteTipo int,TaxID int,
					Tasa money,Coeficiente money,
					AmountGrav money,AmountTax money) x
				Left Outer Join [gen].[Documents] z On x.DocFull=z.Doc
					and x.CbteTipo=z.CbteTipo and z.EntityID=0

			Insert Into [sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,
					DocLet,Doc,DocPto,DocNum,CbteTipo,Trans,
					CustomerID,CustPayID,DocDate,DueDate,FinDate,
					DiscDue,DiscFin,PayTypeID,PayMethID,DaysVal,
					SPersonID,PerSale,PerPaid,Concepto,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,
					AmountOtri,AmountIFac,DiscountG,DiscFinc,Cai,CaiExp,
					WorkID,StockID,EventTypeID,AgentID,TemplateID,PurchaseOrder,
					Note,NoteHeader,NoteFooter,Copies,CreUser)
				Select z.DocID,x.InvTypeID,x.FacTypeID,x.FacItemID,x.DocTypeID,
					x.DocLet,x.Doc,x.DocPto,x.DocNum,x.CbteTipo,x.Trans,
					x.CustomerID,x.CustPayID,x.DocDate,x.DueDate,x.FinDate,
					x.DiscDue,x.DiscFin,x.PayTypeID,x.PayMethID,x.DaysVal,
					x.SPersonID,x.PerSale,x.PerPaid,x.Concepto,
					x.Amount,x.AmountGrav,x.AmountNGra,x.AmountIva,
					x.IvaTasas,x.AmountPIva,x.AmountPIBr,x.AmountPMun,
					x.AmountIInt,x.AmountOtri,x.AmountIFac,x.DiscountG,x.DiscFinc,
					x.Cai,x.CaiExp,x.WorkID,x.StockID,x.EventTypeID,x.AgentID,
					x.TemplateID,x.PurchaseOrder,x.Note,x.NoteHeader,x.NoteFooter,
					x.Copies,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,FacTypeID int,FacItemID int,
						DocTypeID tinyint,DocFull char(16),CbteTipo int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,DueDate smalldatetime,
						FinDate smalldatetime,PayTypeID tinyint,
						PayMethID tinyint,DaysVal int,Trans int,
						DiscDue smallmoney,DiscFin smallmoney,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						CustomerID int,CustPayID int,Amount money,IvaTasas int,
						AmountGrav money,AmountNGra money,AmountIva money,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOtri money,AmountIFac money,
						DiscountG smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						NoteHeader varchar(250),NoteFooter varchar(250),
						Copies tinyint,Concepto int,WorkID int,StockID int,
						EventTypeID int,AgentID int,TemplateID int,
						PurchaseOrder varchar(20)) x
					Left Outer Join [gen].[Documents] z On x.DocFull=z.Doc
						and x.CbteTipo=z.CbteTipo and z.EntityID=0

			Insert Into [sal].[InvoicesDetail]
				(DocID,DisID,OrdID,DesTyp,DesID,Item,PackID,ProductID,BatchID,
					SerialID,WarehID,UnitPrice,Disc1,Disc2,DecPrice,PriceUnit,UnitPCost,
					AverageCost,Quantity,SNTInf,Note)
				Select z.DocID,x.DisID,x.OrdID,x.DesTyp,x.DesID,x.Item,x.PackID,
					x.ProductID,x.BatchID,x.SerialID,x.WarehID,x.UnitPrice,x.Disc1,
					x.Disc2,x.DecPrice,x.PriceUnit,x.UnitPCost,x.AverageCost,x.Quantity,
					x.SNTInf,x.Note
				From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (DocFull char(16),CbteTipo int,DisID int,OrdID int,
						DesTyp char(2),DesID int,Item int,PackID int,ProductID int,
						BatchID int,SerialID int,WarehID int,UnitPrice money,
						Disc1 decimal(12,7),Disc2 decimal(9,2),DecPrice int,PriceUnit bit,
						UnitPCost money,AverageCost money,Quantity int,
						SNTInf bit,Note varchar(250)) x
					Left Outer Join [gen].[Documents] z On x.DocFull=z.Doc
						and x.CbteTipo=z.CbteTipo and z.EntityID=0

			Select z.DocID,x.DocFull,x.CbteTipo
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocFull char(16),CbteTipo int) x
				Left Outer Join [gen].[Documents] z On x.DocFull=z.Doc
					and x.CbteTipo=z.CbteTipo and z.EntityID=0
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


