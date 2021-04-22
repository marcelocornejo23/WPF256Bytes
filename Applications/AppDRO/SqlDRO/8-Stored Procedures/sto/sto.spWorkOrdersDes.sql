Create Or Alter View [sto].[vWorkOrdersDes]
As
	Select a.DocID,a.DocDate,a.DocCauseID,DocCauseName=isnull(j.Name,''),
		a.StockID,a.EventTypeID,EventTypeName=isnull(d.Name,''),
		b.WarehID,b.PackID,LabelPack=isnull(e.LabelCode,''),
		b.ProductID,ProductName=isnull(f.Name,''),
		Detail=isnull(f.Detail,''),BarCode=isnull(f.BarCode,''),
		b.BatchID,BatchName=isnull(g.Batch,''),g.VtoDate,
		b.SerialID,TraceCode=isnull(h.TraceCode,''),
		SerieLength=isnull(h.SerieLength,0),
		UnitItem=isnull(h.UnitItem,0),
		LabelCode=isnull(h.LabelCode,''),
		SNTInf=isnull(h.SNTInf,0),f.CTempID,
		LaboratoryID=isnull(f.LaboratoryID,0),LaboratoryName=isnull(k.Name,''),
		CTempName=ISNULL(i.Name,''),CTempNote=isnull(f.CTempNote,''),
		HTypeID=isnull(f.HTypeID,0),
		CTypeID=isnull(f.CTypeID,0),
		STypeID=isnull(f.STypeID,0),
		QtyOrd=b.QtyRet-b.QtyDes
	From [sto].[DesOrders] a
	Left Outer Join [sto].[DesOrdersDetail] b On a.DocID=b.DocID
	Left Outer Join [snt].[EventTypes] d On a.EventTypeID=d.EventTypeID
	Left Outer Join [pro].[ProdPacks] e On b.PackID=e.PackID
	Left Outer Join [pro].[Products] f On b.ProductID=f.ProductID
	Left Outer Join [pro].[Batchs] g On b.BatchID=g.BatchID
	Left Outer Join [pro].[ProdSerials] h On b.SerialID=h.SerialID
	Left Outer Join [pro].[ConservationTemps] i On f.CTempID=i.CTempID
	Left Outer Join [gen].[StdCauses] j On a.DocCauseID=j.StdCauseID
	Left Outer Join [alf].[Laboratories] k On f.LaboratoryID=k.LaboratoryID
	Where a.StdID='' and b.QtyRet>b.QtyDes
GO

Create Or Alter Procedure [sto].[uspGetWorkOrdersDes] 
(
	@DocID int,
	@StockID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select * From [sto].[vWorkOrdersDes]
			Where StockID=@StockID
				or DocID=@DocID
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


Create Or Alter Procedure [sto].[uspUpdWorkOrdersDes] 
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @Doc char(2)='DC',@WorkID int,
				@DocDate smalldatetime=getdate(),
				@Remitos int,@RemPto int,@RemNum int
			Select @Remitos=Remitos,@RemPto=RemPto 
				From OpenXml (@iDoc,@XmlPath,2) With (Remitos int,RemPto int)
			Exec [sto].[uspAddDispatchNotes] @Doc,@Remitos,@RemPto,
				@DocDate,@UserLog,@RemNum Output
			--Set @RetVal=convert(varchar(20),@RemNum)
			Insert Into [sto].[WorkOrdersDes]
				(SupplierID,AgentID,CarrierID,Priority,ColdType,NotDispatch,Fragile,LargeVolumes,CreUser)
				Select SupplierID,AgentID,CarrierID,Priority,ColdType,NotDispatch,Fragile,LargeVolumes,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,AgentID int,CarrierID int,Priority int,ColdType int,
						NotDispatch bit,Fragile bit,LargeVolumes bit)
			Set @WorkID=(Select Scope_Identity())
			Insert Into [sto].[WorkOrdersDesReEnt]
				(WorkID,Item,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity)
				Select @WorkID,Item,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
					From OpenXml (@iDoc,@XmlPathProdReEnt,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int,Quantity int)
			Insert Into [sto].[Destructions]
				(StockID,EventTypeID,DisID,DocDate,WorkID,CreUser)
				Select x.StockID,x.EventTypeID,isnull(r.DocID,0),@DocDate,@WorkID,@UserLog
					From OpenXml (@iDoc,@XmlPathDocs,2) 
					With (StockID int,EventTypeID int) x
					Left Outer Join (Select EventTypeID,
						Row_Number() Over (Order By EventTypeID) RowNum
						From OpenXml (@iDoc,@XmlPathDocs,2) With (EventTypeID int)) y
						On x.EventTypeID=y.EventTypeID
					Left Outer Join [sto].[DispatchNotes] r On r.Doc=@Doc
						and r.DocPto=@RemPto and @RemNum>0
						and r.DocNum=@RemNum+y.RowNum-1
			Insert Into [sto].[DestructionsDetail]
				(OrdID,PackID,ProductID,BatchID,WarehID,SerialID,Item,Quantity,SNTInf,DocID)
				Select x.OrdID,x.PackID,x.ProductID,x.BatchID,x.WarehID,x.SerialID,x.Item,
					x.Quantity,x.SNTInf,y.DocID
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (EventTypeID int,OrdID int,PackID int,ProductID int,BatchID int,
						WarehID int,SerialID int,Item int,Quantity int,SNTInf bit) x
					Left Outer Join [sto].[Destructions] y On x.EventTypeID=y.EventTypeID
						and y.DocDate=@DocDate
			Exec sp_xml_removedocument @iDoc
			Select a.DocID,a.DocDate,a.EventTypeID,a.WorkID,
				DocPto=isnull(b.DocPto,0),DocNum=isnull(b.DocNum,0),
				Cai=isnull(b.Cai,''),CaiExp=b.CaiExp
			From [sto].[Destructions] a
			Left Outer Join [sto].[DispatchNotes] b On a.DisID=b.DocID
			Where a.DocDate=@DocDate and a.CreUser=@UserLog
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


