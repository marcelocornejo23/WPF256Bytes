Create Or Alter Function [sal].[ufnGetWorkOrdersDev] 
(
	@CustomerID int,@AgentID int,@DocID int
)
Returns Table
As
Return
(	
	Select x.DocID,x.DevID,x.PackID,x.ProductID,x.BatchID,x.SerialID,
		x.SNTInf,x.QtyDoc,LabelPack=isnull(p.LabelCode,''),
		ProductName=isnull(a.Name,''),Detail=isnull(a.Detail,''),
		a.CTypeID,a.HTypeID,a.STypeID,a.BarCode,
		a.LaboratoryID,LaboratoryName=isnull(h.Name,''),
		a.CTempID,a.CTempNote,CTempName=isnull(i.Name,''),
		BatchName=isnull(b.Batch,''),VtoDate=b.VtoDate,
		TraceCode=isnull(c.TraceCode,''),LabelCode=isnull(c.LabelCode,''),
		SerieLength=isnull(c.SerieLength,0),UnitItem=isnull(c.UnitItem,0),
		QtyOrd=isnull(d.QtyOrd,0)-isnull(d.QtyIng,0),
		QtpOrd=isnull(e.QtyOrd,0)-isnull(e.QtyIng,0),
		QtyDev=isnull(f.QtyOrd,0),QtpDev=isnull(g.QtyOrd,0),
		Active=isnull(c.Active,0)
	From (
		Select a.DocID,a.DevID,b.PackID,b.ProductID,b.BatchID,b.SerialID,b.SNTInf,QtyDoc=b.Quantity
			From [sal].[DevOrders] a
			Left Outer Join [sal].[DispatchNotesDetail] b On a.DevID=b.DocID
			Where a.DevLet='R'
				and (a.CustomerID=@CustomerID or @CustomerID=0)
				and (a.AgentID=@AgentID or @AgentID=0)
				and (a.DocID=@DocID or @DocID=0)
		Union
		Select a.DocID,a.DevID,b.PackID,b.ProductID,b.BatchID,b.SerialID,b.SNTInf,QtyDoc=b.Quantity
			From [sal].[DevOrders] a
			Left Outer Join [sal].[InvoicesDetail] b On a.DevID=b.DocID
			Where a.DevLet In ('A','B','C')
				and (a.CustomerID=@CustomerID or @CustomerID=0)
				and (a.AgentID=@AgentID or @AgentID=0)
				and (a.DocID=@DocID or @DocID=0)
		Union
		Select a.DocID,a.DevID,b.PackID,b.ProductID,b.BatchID,b.SerialID,SNTInf=0,QtyDoc=b.QtyNeg
			From [sal].[DevOrders] a
			Left Outer Join [sto].[AdjustmentsNegDetail] b On a.DevID=b.DocID
			Where a.DevLet='X'
				and (a.CustomerID=@CustomerID or @CustomerID=0)
				and (a.AgentID=@AgentID or @AgentID=0)
				and (a.DocID=@DocID or @DocID=0)
		) x
	Left Outer Join [pro].[Products] a On x.ProductID=a.ProductID
	Left Outer Join [pro].[Batchs] b On x.BatchID=b.BatchID
	Left Outer Join [pro].[ProdSerials] c On x.SerialID=c.SerialID
	Left Outer Join [sal].[DevOrdersDetail] d On x.DocID=d.DocID
		and d.ProductID=x.ProductID and d.BatchID=x.BatchID
		and d.SerialID=x.SerialID
	Left Outer Join [sal].[DevOrdersDetail] e On x.DocID=e.DocID
		and e.ProductID=x.ProductID and e.BatchID=x.BatchID
		and e.SerialID=0 and x.SerialID>0
	Left Outer Join [sal].[vDevOrdersDetSum] f On x.DevID=f.DevID
		and f.DocID<>x.DocID
		and f.ProductID=x.ProductID and f.BatchID=x.BatchID
		and f.SerialID=x.SerialID
	Left Outer Join [sal].[vDevOrdersDetSum] g On x.DevID=g.DevID
		and g.DocID<>x.DocID
		and g.ProductID=x.ProductID and g.BatchID=x.BatchID
		and g.SerialID=0 and x.SerialID>0
	Left Outer Join [alf].[Laboratories] h On a.LaboratoryID=h.LaboratoryID
	Left Outer Join [pro].[ConservationTemps] i On a.CTempID=i.CTempID
	Left Outer Join [pro].[ProdPacks] p On x.PackID=p.PackID
)
GO

Create Or Alter Procedure [sal].[uspGetWorkOrdersDev] 
(
	@CustomerID int,@AgentID int,
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select b.DevLet,b.DevFCE,b.DevPto,b.DevNum,b.InTransit,
			b.DocDate,b.StockID,b.Recall,b.SNTCancel,b.Priority,
			b.CustomerID,b.CustomerName,b.ProvCode,b.CityName,
			b.AgentID,b.AgentName,b.AgentAddress,
			b.AgentCityID,b.AgentCityName,b.AgentProvCode,
			b.AgentCuit,b.AgentGln,b.CarrierID,b.CarrierName,
			b.DOrdTypeID,DOrdTypeName=isnull(c.Name,''),
			b.DocCauseID,DocCauseName=isnull(d.Name,''),a.*
			From [sal].[ufnGetWorkOrdersDev](@CustomerID,@AgentID,@DocID) a
			Left Outer Join [sal].[vDevOrders] b On a.DocID=b.DocID
			Left Outer Join [sal].[DevOrderTypes] c On b.DOrdTypeID=c.DOrdTypeID
			Left Outer Join [gen].[StdCauses] d On b.DocCauseID=d.StdCauseID
			Where b.StdID='' and 
				(a.QtyOrd>0 or a.QtpOrd>0) and a.Active=0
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

Create Or Alter Procedure [sal].[uspUpdWorkOrdersDev] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDocs varchar(100),@XmlPathDetail varchar(100),
	@XmlPathProdReEnt varchar(100),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Set @Flag=1
		--Set @RetVal=''
		Begin Transaction
			Declare @WorkID int,@DocDate smalldatetime=getdate()
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[WorkOrdersDev]
				(CustomerID,AgentID,CreUser)
				Select CustomerID,AgentID,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,AgentID int)
			Set @WorkID=(Select Scope_Identity())
			Insert Into [sal].[WorkOrdersDevReEnt]
				(WorkID,Item,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity)
				Select @WorkID,Item,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
					From OpenXml (@iDoc,@XmlPathProdReEnt,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int,Quantity int)
			Insert Into [sal].[DevReceivings]
				(WorkID,StockID,DocDate,EventTypeID,CreUser)
				Select @WorkID,x.StockID,@DocDate,x.EventTypeID,@UserLog
					From OpenXml (@iDoc,@XmlPathDocs,2) 
					With (StockID int,EventTypeID int) x
			Insert Into [sal].[DevReceivingsDetail]
				(DocID,OrdID,PackID,ProductID,BatchID,SerialID,Quantity,SNTInf,AlertMsg,Note)
				Select y.DocID,x.OrdID,x.PackID,x.ProductID,x.BatchID,x.SerialID,
					x.Quantity,x.SNTInf,x.AlertMsg,x.Note
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (OrdID int,PackID int,ProductID int,BatchID int,
						WarehID int,SerialID int,Quantity int,SNTInf bit,
						EventTypeID int,AlertMsg varchar(250),Note varchar(250)) x
					Left Outer Join [sal].[DevReceivings] y On x.EventTypeID=y.EventTypeID
						and y.WorkID=@WorkID
					Where y.DocID is not null
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


