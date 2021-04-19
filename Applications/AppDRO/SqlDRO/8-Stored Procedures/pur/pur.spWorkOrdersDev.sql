Create Or Alter View [pur].[vWorkOrdersDev]
As
	Select a.DocID,a.DocDate,a.DocCauseID,DocCauseName=isnull(j.Name,''),
		a.SupplierID,SupplierName=c.Name,CityName=c.CityName,
		Address=c.AddressStreet,PostalCode=c.PostalCode,
		Cuit=c.Cuit,IvaName=c.IvaName,a.Priority,a.Recall,
		a.StockID,a.DOrdTypeID,DOrdTypeName=isnull(d.Name,''),
		b.WarehID,b.PackID,LabelPack=isnull(e.LabelCode,''),
		b.ProductID,ProductName=isnull(f.Name,''),
		Detail=isnull(f.Detail,''),
		BarCode=isnull(f.BarCode,''),
		b.BatchID,BatchName=isnull(g.Batch,''),g.VtoDate,
		b.SerialID,TraceCode=isnull(h.TraceCode,''),
		SerieLength=isnull(h.SerieLength,0),
		UnitItem=isnull(h.UnitItem,0),
		LabelCode=isnull(h.LabelCode,''),
		SNTInf=isnull(h.SNTInf,0),
		LaboratoryID=isnull(f.LaboratoryID,0),LaboratoryName=isnull(k.Name,''),
		CTempID=isnull(f.CTempID,0),
		CTempName=ISNULL(i.Name,''),CTempNote=isnull(f.CTempNote,''),
		HTypeID=isnull(f.HTypeID,0),
		CTypeID=isnull(f.CTypeID,0),
		STypeID=isnull(f.STypeID,0),
		QtyOrd=b.QtyDev-b.QtyDes
	From [pur].[DevOrders] a
	Left Outer Join [pur].[DevOrdersDetail] b On a.DocID=b.DocID
	Left Outer Join [pur].[vSuppliers] c On a.SupplierID=c.SupplierID
	Left Outer Join [pur].[DevOrderTypes] d On a.DOrdTypeID=d.DOrdTypeID
	Left Outer Join [pro].[ProdPacks] e On b.PackID=e.PackID
	Left Outer Join [pro].[Products] f On b.ProductID=f.ProductID
	Left Outer Join [pro].[Batchs] g On b.BatchID=g.BatchID
	Left Outer Join [pro].[ProdSerials] h On b.SerialID=h.SerialID
	Left Outer Join [pro].[ConservationTemps] i On f.CTempID=i.CTempID
	Left Outer Join [gen].[StdCauses] j On a.DocCauseID=j.StdCauseID
	Left Outer Join [alf].[Laboratories] k On f.LaboratoryID=k.LaboratoryID
	Left Outer Join [pro].[SaleTypes] l On f.HTypeID=l.HTypeID
	Left Outer Join [alf].[ControlTypes] m On f.CTypeID=m.CTypeID
	Left Outer Join [alf].[SaleTypes] n On f.STypeID=n.STypeID
	Where a.StdID='' and b.QtyDev>b.QtyDes
GO

Create Or Alter Procedure [pur].[uspGetWorkOrdersDev] 
(
	@DocID int,@SupplierID int,
	@StockID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select * From [pur].[vWorkOrdersDev]
			Where (SupplierID=@SupplierID and StockID=@StockID)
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

Create Or Alter Procedure [pur].[uspUpdWorkOrdersDev] 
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
			Insert Into [pur].[WorkOrdersDev]
				(SupplierID,AgentID,CarrierID,Priority,ColdType,NotDispatch,Fragile,LargeVolumes,CreUser)
				Select SupplierID,AgentID,CarrierID,Priority,ColdType,NotDispatch,Fragile,LargeVolumes,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,AgentID int,CarrierID int,Priority int,ColdType int,
						NotDispatch bit,Fragile bit,LargeVolumes bit)
			Set @WorkID=(Select Scope_Identity())
			Insert Into [pur].[WorkOrdersDevReEnt]
				(WorkID,Item,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity)
				Select @WorkID,Item,PackID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
					From OpenXml (@iDoc,@XmlPathProdReEnt,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int,Quantity int)
			Insert Into [pur].[Devolutions]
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
			Insert Into [pur].[DevolutionsDetail]
				(OrdID,PackID,ProductID,BatchID,WarehID,SerialID,CostID,Item,Quantity,SNTInf,DocID)
				Select x.OrdID,x.PackID,x.ProductID,x.BatchID,x.WarehID,x.SerialID,x.CostID,x.Item,
					x.Quantity,x.SNTInf,y.DocID
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (EventTypeID int,OrdID int,PackID int,ProductID int,BatchID int,
						WarehID int,SerialID int,CostID int,Item int,Quantity int,SNTInf bit) x
					Left Outer Join [pur].[Devolutions] y On x.EventTypeID=y.EventTypeID
						and y.DocDate=@DocDate
			Exec sp_xml_removedocument @iDoc
			Select a.DocID,a.DocDate,a.EventTypeID,a.WorkID,
				DocPto=isnull(b.DocPto,0),DocNum=isnull(b.DocNum,0),
				Cai=isnull(b.Cai,''),CaiExp=b.CaiExp
			From [pur].[Devolutions] a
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





