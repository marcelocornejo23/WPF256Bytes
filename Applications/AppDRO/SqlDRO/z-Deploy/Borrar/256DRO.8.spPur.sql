IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsDevolutionsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsDevolutionsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDevolutions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDevolutions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsDevolutions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsDevolutions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsDevolutions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsDevolutions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsDevolutions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsDevolutions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsDevolutions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsDevolutions]
GO

Create Procedure [pur].[uspGetDocsDevolutionsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.Quantity,a.SNTInf
			From [pur].[DevolutionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.Quantity,a.SNTInf
			From [pur].[DevolutionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity,a.SNTInf
			From [pur].[DevolutionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdPacks] c On a.PackID=c.PackID
			Where a.DocID=@DocID and a.PackID<>0
		Set @Flag=@@Rowcount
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


Create Procedure [pur].[uspUpdDocsDevolutionsDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[DevolutionsDetail] 
				Where DocID=@DocID
			Insert Into [pur].[DevolutionsDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,Quantity,SNTInf,OrdID)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.Quantity,x.SNTInf,x.OrdID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,Quantity int,SNTInf bit,OrdID int) x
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

Create Procedure [pur].[uspGetDevolutions]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [pur].[vDocDevolutions]
End	
GO

Create Procedure [pur].[uspAddDocsDevolutions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int
			Insert Into [pur].[Devolutions]
				(DocLet,DocPto,DocNum,StockID,WareHID,DocDate,SupplierID,EventTypeID,
					LogAgentID,ShipTypeID,SignDispatchNotes,Priority,NotDispatch,
					ColdType,LargeVolume,FixCarrier,CarrierID,PackID,ShipID,ShipDate,
					Cai,CaiExp,Note,CreUser)
				Select DocLet,DocPto,DocNum,StockID,WareHID,DocDate,SupplierID,EventTypeID,
					LogAgentID,ShipTypeID,SignDispatchNotes,Priority,NotDispatch,
					ColdType,LargeVolume,FixCarrier,CarrierID,PackID,ShipID,ShipDate,
					Cai,CaiExp,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocLet char(1),DocPto int,DocNum int,StockID int,WareHID int,
						DocDate smalldatetime,SupplierID int,EventTypeID int,LogAgentID int,
						ShipTypeID int,SignDispatchNotes bit,Priority int,NotDispatch bit,
						ColdType int,LargeVolume bit,FixCarrier bit,CarrierID int,
						PackID int,ShipID int,ShipDate datetime,Cai char(14),CaiExp date,
						Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsDevolutionsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
		If @idoc is not null Exec sp_xml_removedocument @idoc
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelDocsDevolutions] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Devolutions]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsDevolutions] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Souser varchar(100),
			@Sql varchar(1000),@Index int=0
		Set @Souser='[pur].[vDopDevolutions]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[pur].[vDosDevolutions]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocDevolutions]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspActDocsDevolutions] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Devolutions] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Devolutions]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsDevOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsDevOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDevOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsDevOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsDevOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsDevOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsDevOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsDevOrders]
GO

Create Procedure [pur].[uspGetDocsDevOrdersDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.QtyDev,a.QtyDes
			From [pur].[DevOrdersDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.QtyDev,a.QtyDes
			From [pur].[DevOrdersDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.QtyDev,a.QtyDes
			From [pur].[DevOrdersDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdPacks] c On a.PackID=c.PackID
			Where a.DocID=@DocID and a.PackID<>0
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdDocsDevOrdersDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[DevOrdersDetail] 
				Where DocID=@DocID
			Insert Into [pur].[DevOrdersDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,QtyDev,QtyDes)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.QtyDev,x.QtyDes
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,QtyDev int,QtyDes int) x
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

Create Procedure [pur].[uspGetDevOrders]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [pur].[vDocDevOrders]
End	
GO

Create Procedure [pur].[uspAddDocsDevOrders]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int
			Insert Into [pur].[DevOrders]
				(StockID,SupplierID,WareHID,DocDate,DOrdTypeID,DocCauseID,
					IngDoc,IngID,Priority,Note,CreUser)
				Select StockID,SupplierID,WareHID,DocDate,DOrdTypeID,DocCauseID,
					IngDoc,IngID,Priority,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,StockID int,WareHID int,DocCauseID int,
						DOrdTypeID int,IngDoc char(2),IngID int,Priority int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsDevOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
		If @idoc is not null Exec sp_xml_removedocument @idoc
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsDevOrders]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[DevOrders]
				Set SupplierID=x.SupplierID,StockID=x.StockID,WareHID=x.WareHID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					DOrdTypeID=x.DOrdTypeID,IngDoc=x.IngDoc,
					IngID=x.IngID,Priority=x.Priority,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[DevOrders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,SupplierID int,StockID int,WareHID int,DocCauseID int,
						DOrdTypeID int,IngDoc char(2),IngID int,Priority int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsDevOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspDelDocsDevOrders] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[DevOrders]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsDevOrders] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Souser varchar(100),
			@Sql varchar(1000),@Index int=0
		Set @Souser='[pur].[vDopDevOrders]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[pur].[vDosDevOrders]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocDevOrders]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspActDocsDevOrders] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[DevOrders] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[DevOrders]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudDevOrderTypes]
GO

Create Procedure [pur].[uspGetDevOrderTypes]
As
Begin
	Select DOrdTypeID,Name
		From [pur].[DevOrderTypes]
End	
GO

Create Procedure [pur].[uspAddCrudDevOrderTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[DevOrderTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [pur].[uspUpdCrudDevOrderTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[DevOrderTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[DevOrderTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DOrdTypeID int,Name varchar(30)) x
				Where a.DOrdTypeID=x.DOrdTypeID	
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

Create Procedure [pur].[uspDelCrudDevOrderTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[DevOrderTypes]
			Where DOrdTypeID In (Select DOrdTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DOrdTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudDevOrderTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[DevOrderTypes]'
		Set @Columns='DOrdTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypeSupp]	
GO

Create Procedure [pur].[uspGetFacTypes]
As
Begin
	Select FacTypeID,Name,InvTypeID,Active
		From [pur].[FacTypes]
		Where Enabled=1
End	
GO

Create Procedure [pur].[uspGetFacTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.FacTypeID,a.Name,
				a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,IsDefault=0,OrdNum=0,
				DecPrice=2,DruPrice=0,UniPrice=0,EnabledPBase=0,
				EnabledDisc1=1,EnabledDisc2=1,EnabledPrice=0
				From [pur].[FacTypes] a
				Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.SupplierID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(b.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum,
				b.DecPrice,b.DruPrice,b.UniPrice,b.EnabledPBase,
				b.EnabledDisc1,b.EnabledDisc2,b.EnabledPrice
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,DecPrice,DruPrice,UniPrice,
					EnabledPBase,EnabledDisc1,EnabledDisc2,
					EnabledPrice,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,DecPrice,DruPrice,UniPrice,
					EnabledPBase,EnabledDisc1,EnabledDisc2,
					EnabledPrice,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7),
						DruPrice bit,UniPrice bit,EnabledPBase bit,EnabledDisc1 bit,
						EnabledDisc2 bit,EnabledPrice bit,DecPrice tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [pur].[uspUpdCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[FacTypes]
				Set Name=x.Name,Active=x.Active,InvTypeID=x.InvTypeID,
					AccAcrID=x.AccAcrID,DruPrice=x.DruPrice,DecPrice=x.DecPrice,
					UniPrice=x.UniPrice,EnabledPBase=x.EnabledPBase,
					EnabledDisc1=x.EnabledDisc1,EnabledDisc2=x.EnabledDisc2,
					EnabledPrice=x.EnabledPrice,UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),DecPrice tinyint,
					Active bit,InvTypeID tinyint,AccAcrID char(7),
					DruPrice bit,UniPrice bit,EnabledPBase bit,
					EnabledDisc1 bit,EnabledDisc2 bit,EnabledPrice bit) x
				Where a.FacTypeID=x.FacTypeID	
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

Create Procedure [pur].[uspDelCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[FacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,AccAcrID,
			DecPrice,UniPrice,DruPrice,
			EnabledPBase,EnabledDisc1,EnabledDisc2,EnabledPrice,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudLaboratoriesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudLaboratoriesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudLaboratoriesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudLaboratoriesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetLaboratoriesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetLaboratoriesSupp]
GO

Create Procedure [pur].[uspGetLaboratoriesSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.LaboratoryID,a.Name,a.Active,SuppPayID=0
				From [alf].[Laboratories] a
		Else
			Select a.SupplierID,a.LaboratoryID,Name=isnull(b.Name,''),a.Active,a.SuppPayID
				From [pur].[LaboratoriesSupp] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspGetCrudLaboratoriesSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.LaboratoryID,LaboratoryName=isnull(b.Name,''),
			a.Active,a.SuppPayID,SuppPayName=isnull(c.Name,'')
			From [pur].[LaboratoriesSupp] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [pur].[Suppliers] c On a.SuppPayID=c.SupplierID
			Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudLaboratoriesSupp]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[LaboratoriesSupp]
				Where SupplierID=@EntityID and LaboratoryID Not in
					(Select LaboratoryID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LaboratoryID int)) 
			Update [pur].[LaboratoriesSupp]
				Set Active=x.Active,SuppPayID=x.SuppPayID,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[LaboratoriesSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Active bit,SuppPayID int) x
				Where a.SupplierID=@EntityID and a.LaboratoryID=x.LaboratoryID
			Insert Into [pur].[LaboratoriesSupp]
				(SupplierID,LaboratoryID,Active,SuppPayID,UpdUser)
				Select @EntityID,x.LaboratoryID,x.Active,x.SuppPayID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,LaboratoryID int,Active bit,SuppPayID int) x
					Left Outer Join [pur].[LaboratoriesSupp] y On 
						@EntityID=y.SupplierID and x.LaboratoryID=y.LaboratoryID
					Where y.SupplierID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudLogAgentSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudLogAgentSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudLogAgentSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudLogAgentSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetLogAgentSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetLogAgentSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetLogAgents]
GO

Create Procedure [pur].[uspGetLogAgents]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetLogAgents '',0,'marcelo'
--Exec pur.uspGetLogAgents 'L',0,'marcelo'
--Exec pur.uspGetLogAgents '443',0,'marcelo'
--Exec pur.uspGetLogAgents '30589508072',0,'marcelo'
--Exec pur.uspGetLogAgents '7795355000005',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select LogAgentID,LogAgentName,CityID,CityName,ProvinceID,
				Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
				Address,AddressNote,
				PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
				From [pur].[vLogAgents]
				Where @SearchText='' 
					OR Substring(LogAgentName,1,len(@SearchText))=@SearchText
		Else
			Begin
				If Len(@SearchText)<6
					Select LogAgentID,LogAgentName,CityID,CityName,ProvinceID,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [pur].[vLogAgents]
						Where Convert(int,@SearchText)=LogAgentID
				Else
					Select LogAgentID,LogAgentName,CityID,CityName,ProvinceID,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [pur].[vLogAgents]
						Where ((Len(@SearchText)=11 and Cuit=@SearchText))
							or ((Len(@SearchText)=13 and Gln=@SearchText))
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [pur].[uspGetLogAgentSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.LogAgentID,a.LogAgentName,a.Gln,
				a.ATypeID,a.ATypeName,a.GlnActive,
				a.Active,OrdNum=0,a.Address,
				CityID=isnull(a.CityID,0),
				PostalCode=isnull(a.PostalCode,''),
				CityName=isnull(a.CityName,''),
				ProvinceID=isnull(a.ProvinceID,''),
				ProvinceName=isnull(a.ProvinceName,''),
				CityPostalCode=isnull(a.CityPostalCode,''),a.Vacations
				From [pur].[vLogAgents] a
		Else
			Select a.SupplierID,a.LogAgentID,
				LogAgentName=isnull(b.LogAgentName,''),
				b.Gln,b.ATypeID,b.ATypeName,b.GlnActive,
				a.Active,a.OrdNum,Address=isnull(b.Address,''),
				CityID=isnull(b.CityID,0),
				PostalCode=isnull(b.PostalCode,''),
				CityName=isnull(b.CityName,''),
				ProvinceID=isnull(b.ProvinceID,''),
				ProvinceName=isnull(b.ProvinceName,''),
				CityPostalCode=isnull(b.CityPostalCode,''),b.Vacations
				From [pur].[LogAgentSupp] a
				Left Outer Join [pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
				Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspGetCrudLogAgentSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.LogAgentID,LogAgentName=isnull(b.LogAgentName,''),
			City=case when b.cityname is null then '' 
				else b.ProvinceID+' '+rtrim(b.CityName) end,
			Gln=isnull(b.Gln,''),a.Active,a.OrdNum
			From [pur].[LogAgentSupp] a
			Left Outer Join [pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
			Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdCrudLogAgentSupp]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[LogAgentSupp]
				Where SupplierID=@EntityID and LogAgentID Not in
					(Select LogAgentID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LogAgentID int)) 
			Update [pur].[LogAgentSupp]
				Set Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[LogAgentSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LogAgentID int,Active bit,OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.LogAgentID=x.LogAgentID
			Insert Into [pur].[LogAgentSupp]
				(SupplierID,LogAgentID,Active,OrdNum,UpdUser)
				Select @EntityID,x.LogAgentID,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,LogAgentID int,Active bit,
						OrdNum tinyint) x
					Left Outer Join [pur].[LogAgentSupp] y On 
						@EntityID=y.SupplierID and x.LogAgentID=y.LogAgentID
					Where y.SupplierID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsOrders]
GO

Create Procedure [pur].[uspGetDocsOrdersDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,
			a.QtySeg,a.QtyRep,QtyOrd=a.QtySeg+a.QtyRep,
			a.IngSeg,a.IngRep,IngOrd=a.IngSeg+a.IngRep,
			a.NoCost,a.Canceled
			From [pur].[OrdersDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Where a.DocID=@DocID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdDocsOrdersDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[OrdersDetail] 
				Where DocID=@DocID
			Insert Into [pur].[OrdersDetail]
				(DocID,Item,ProductID,ExpDate,UnitPrice,Disc1,Disc2,
					DecPrice,QtySeg,QtyRep,IngSeg,IngRep,NoCost,Canceled)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.QtySeg,x.QtyRep,
					x.IngSeg,x.IngRep,x.NoCost,x.Canceled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,
						QtySeg int,QtyRep int,IngSeg int,IngRep int,
						NoCost bit,Canceled bit) x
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

Create Procedure [pur].[uspGetOrders]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,stdid,
		detour,complaint,ticket
		From [pur].[vDocOrders] a
End	
GO

Create Procedure [pur].[uspAddDocsOrders]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int
			Insert Into [pur].[Orders]
				(StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					Discount1,Discount2,DiscFinc,DecPrice,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					Discount1,Discount2,DiscFinc,DecPrice,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,DaysExp int,DaysFin int,
						DocDate smalldatetime,Priority tinyint,
						Discount1 smallmoney,Discount2 smallmoney,
						DiscFinc smallmoney,DecPrice tinyint,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspUpdDocsOrders]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[Orders]
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					LaboratoryID=x.LaboratoryID,PayTypeID=x.PayTypeID,
					DaysExp=x.DaysExp,DaysFin=x.DaysFin,DocDate=x.DocDate,
					Discount1=x.Discount1,Discount2=x.Discount2,
					DiscFinc=x.DiscFinc,StdID=x.StdID,Note=x.Note,
					DecPrice=x.DecPrice,UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Orders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,DaysExp int,DaysFin int,
						DocDate smalldatetime,Priority tinyint,DecPrice tinyint,
						Discount1 smallmoney,Discount2 smallmoney,
						DiscFinc smallmoney,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspDelDocsOrders] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Orders]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsOrders] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[pur].[vDopOrders] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocOrders]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspActDocsOrders] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Orders] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Orders]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudPanelGroups]
GO

Create Procedure [pur].[uspGetPanelGroups]
As
Begin
	Select PanelGroupID,Name,Active
		From [pur].[PanelGroups]
		Where Enabled=1
End	
GO

Create Procedure [pur].[uspAddCrudPanelGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[PanelGroups]
				(Name,Active,OrdNum,CreUser)
				Select Name,Active,OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,OrdNum tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [pur].[uspUpdCrudPanelGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[PanelGroups]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[PanelGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PanelGroupID int,Name varchar(50),
						Active bit,OrdNum tinyint) x
				Where a.PanelGroupID=x.PanelGroupID	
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

Create Procedure [pur].[uspDelCrudPanelGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspActCrudPanelGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[PanelGroups]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Procedure [pur].[uspGetCrudPanelGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[PanelGroups]'
		Set @Columns='PanelGroupID,name,active,enabled,ordnum,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsQuoteRequestsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsQuoteRequestsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsQuoteRequestsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsQuoteRequestsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsQuoteRequests]
GO

Create Procedure [pur].[uspGetDocsQuoteRequestsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,
			a.QtyOrd,a.QtyCot,a.NoCost,a.Canceled
			From [pur].[QuoteRequestsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Where a.DocID=@DocID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdDocsQuoteRequestsDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[QuoteRequestsDetail] 
				Where DocID=@DocID
			Insert Into [pur].[QuoteRequestsDetail]
				(DocID,Item,ProductID,ExpDate,UnitPrice,Disc1,Disc2,
					DecPrice,QtyOrd,QtyCot,NoCost,Canceled)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.QtyOrd,x.QtyCot,
					x.NoCost,x.Canceled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,
						QtyOrd int,QtyCot int,
						NoCost bit,Canceled bit) x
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

Create Procedure [pur].[uspGetQuoteRequests]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,stdid,
		detour,complaint,ticket
		From [pur].[vDocQuoteRequests] a
End	
GO

Create Procedure [pur].[uspAddDocsQuoteRequests]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int
			Insert Into [pur].[QuoteRequests]
				(StockID,InvTypeID,FacTypeID,SupplierID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					DiscFinc,DecPrice,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,SupplierID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					DiscFinc,DecPrice,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,LaboratoryID int,DecPrice tinyint,
						PayTypeID tinyint,DaysExp int,DaysFin int,
						DocDate smalldatetime,Priority tinyint,
						DiscFinc smallmoney,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsQuoteRequestsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspUpdDocsQuoteRequests]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[QuoteRequests]
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					SupplierID=x.SupplierID,DecPrice=x.DecPrice,
					LaboratoryID=x.LaboratoryID,PayTypeID=x.PayTypeID,
					DaysExp=x.DaysExp,DaysFin=x.DaysFin,DocDate=x.DocDate,
					DiscFinc=x.DiscFinc,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[QuoteRequests] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,DaysExp int,DaysFin int,DecPrice tinyint,
						DocDate smalldatetime,Priority tinyint,
						Discount1 smallmoney,Discount2 smallmoney,
						DiscFinc smallmoney,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsQuoteRequestsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspDelDocsQuoteRequests] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[QuoteRequests]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsQuoteRequests] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[pur].[vDopQuoteRequests] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocQuoteRequests]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspActDocsQuoteRequests] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[QuoteRequests] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[QuoteRequests]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsReceivingsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsReceivingsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsReceivingsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsReceivingsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsReceivings]
GO

Create Procedure [pur].[uspGetDocsReceivingsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,a.WareHID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.BatchID,Batch=isnull(c.Batch,''),ExpDate=c.ExpDate,
			a.QtyRem,a.QtyIng,a.QtyDev,a.QtySer,
			a.Controlled,a.ConUser,a.ConDate,a.Retained,
			a.SNTInf,a.Serialized,a.Labelled
			From [pur].[ReceivingsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Where a.DocID=@DocID
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspUpdDocsReceivingsDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[ReceivingsDetail] 
				Where DocID=@DocID
			Insert Into [pur].[ReceivingsDetail]
				(DocID,WareHID,Item,ProductID,BatchID,QtyRem,QtyIng,QtyDev,
					SNTInf,Serialized,Labelled)
				Select @DocID,x.WareHID,x.Item,x.ProductID,x.BatchID,
					x.QtyRem,x.QtyIng,x.QtyDev,
					x.SNTInf,x.Serialized,x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WareHID int,Item int,ProductID int,
						BatchID int,QtyRem int,QtyIng int,QtyDev int,
						SNTInf bit,Serialized bit,Labelled bit) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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

Create Procedure [pur].[uspGetReceivings]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,
		stdid,detour,complaint,ticket
		From [pur].[vDocReceivings] a
End	
GO

Create Procedure [pur].[uspAddDocsReceivings]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@XmlPathOrders varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int
			Insert Into [pur].[Receivings]
				(StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,LogAgentID,CarrierID,EventTypeID,DocDate,
					RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,
					StdID,StdCauseID,StdNote,Priority,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,LogAgentID,CarrierID,EventTypeID,DocDate,
					RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,
					StdID,StdCauseID,StdNote,
					Priority,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,SupplierID int,
						SuppPayID int,LaboratoryID int,LogAgentID int,CarrierID int,
						EventTypeID int,DocDate smalldatetime,Priority int,
						RemLet char(1),RemPto int,RemNum int,
						InvLet char(1),InvPto int,InvNum int,Note varchar(250),
						StdID char(1),StdCauseID int,StdNote varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsReceivingsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsReceivings]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@XmlPathOrders varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[Receivings]
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					LaboratoryID=x.LaboratoryID,LogAgentID=x.LogAgentID,
					EventTypeID=x.EventTypeID,Priority=x.Priority,DocDate=x.DocDate,
					RemLet=x.RemLet,RemPto=x.RemPto,RemNum=x.RemNum,
					InvLet=x.InvLet,InvPto=x.InvPto,InvNum=x.InvNum,
					CarrierID=x.CarrierID,StdID=x.StdID,Note=x.Note,
					StdCauseID=x.StdCauseID,StdNote=x.StdNote,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Receivings] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WareHID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,LogAgentID int,
						CarrierID int,EventTypeID int,DocDate smalldatetime,Priority int,
						RemLet char(1),RemPto int,RemNum int,
						InvLet char(1),InvPto int,InvNum int,
						Note varchar(250),StdID char(1),StdCauseID int,StdNote varchar(250))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsReceivingsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspDelDocsReceivings] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Receivings]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetDocsReceivings] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[pur].[vDopReceivings] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocReceivings]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

Create Procedure [pur].[uspActDocsReceivings] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Receivings] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Receivings]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSuppliers]
GO

Create Procedure [pur].[uspGetSuppliers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetSuppliers '',0,'marcelo'
--Exec pur.uspGetSuppliers 'L',0,'marcelo'
--Exec pur.uspGetSuppliers '43',0,'marcelo'
--Exec pur.uspGetSuppliers '30583783519',0,'marcelo'
--Exec pur.uspGetSuppliers '7795355000005',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.SupplierID,a.Name,b.provinceid,
				cityname=b.name,a.active,a.phone,a.cuit,a.gln
				From [pur].[Suppliers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
		Else
			Begin
				If Len(@SearchText)<6
					Select a.SupplierID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit,a.gln
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.SupplierID
							and a.Enabled=1
				Else
					Select a.SupplierID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit,a.gln
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (((Len(@SearchText)=11 and a.Cuit=@SearchText))
							or ((Len(@SearchText)=13 and a.Gln=@SearchText)))
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO


Create Procedure [pur].[uspAddCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathRetencionesIB varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathLaboratories varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[Suppliers]
				(Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,IngBTypeID,
					IngBInsc,AccDeuID,AccAcrID,PanelGroupID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,Discount1,Discount2,DiscFinc,NoteInv,
					ATypeID,Gln,GlnActive,InvTypeID,InvProd,NoteDoc,
					VacationsDateIni,VacationsDateEnd,CreUser)
				Select Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,PanelGroupID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,Discount1,Discount2,DiscFinc,NoteInv,
					ATypeID,Gln,GlnActive,InvTypeID,InvProd,NoteDoc,
					VacationsDateIni,VacationsDateEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						PayTypeID tinyint,GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),DaysExp int,
						AccDeuID char(7),AccAcrID char(7),DaysFin int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),
						AddressStreet varchar(80),PanelGroupID int,
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						InvTypeID tinyint,InvProd bit,NoteDoc varchar(250),
						ATypeID int,Gln char(13),GlnActive bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypeSupp] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLogAgentSupp] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLaboratoriesSupp] @XmlPathLaboratories,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspUpdCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathRetencionesIB varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathLaboratories varchar(100),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[Suppliers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					SuppTypeID=x.SuppTypeID,TaxName=x.TaxName,
					Cuit=x.Cuit,IvaID=x.IvaID,DaysExp=x.DaysExp,
					PayTypeID=x.PayTypeID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,BankID=x.BankID,
					BankAccount=x.BankAccount,CBU=x.CBU,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					InvTypeID=x.InvTypeID,InvProd=x.InvProd,
					NoteDoc=x.NoteDoc,ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,
					PanelGroupID=x.PanelGroupID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,Name varchar(50),Active bit,AdmDoc bit,
						SuppGroupID tinyint,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),
						IvaID tinyint,PayTypeID tinyint,GciaTypeID tinyint,
						GciaInsc char(10),IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),DaysExp int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),DaysFin int,
						AddressStreet varchar(80),PanelGroupID int,
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						InvTypeID tinyint,InvProd bit,NoteDoc varchar(250),
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.SupplierID=x.SupplierID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select SupplierID 
				From OpenXml (@iDoc,@XmlPath,2) With (SupplierID int))			
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypeSupp] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLogAgentSupp] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLaboratoriesSupp] @XmlPathLaboratories,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspDelCrudSuppliers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspActCrudSuppliers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Suppliers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [pur].[uspGetCrudSuppliers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(700),@Sql varchar(1000)
		Set @Source='[pur].[vSuppliers]'
		Set @Columns='SupplierID,name,active,enabled,admdoc,supptypeid,taxname,cuit,ivaid,
			paytypeid,daysexp,daysfin,gciatypeid,gciainsc,ingbtypeid,ingbinsc,accdeuid,
			accacrid,cai,caiexp,bankid,bankaccount,cbu,email,phone,fax,contact,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provinceid,provincename,
			schedule,note,upduser,upddate,creuser,credate,noteinv,
			accdeuname,accacrname,discount1,discount2,discfinc,
			vacations,VacationsDateIni,VacationsDateEnd,panelgroupid,
			invtypeid,invprod,notedoc,atypeid,gln,glnactive' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepSuppliers]
GO
Create Procedure [pur].[uspRepSuppliers]
(
	@Filter int,
	@InvTypeID tinyint,@SuppGroupID tinyint,
	@SuppTypeID tinyint,@ATypeID tinyint,
	@PayTypeID tinyint,
	@ProvinceID char(2),@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.Discount1,a.Discount2,a.DiscFinc,
			a.VacationsDateIni,a.VacationsDateEnd,a.NoteInv,a.PostalCode,
			a.SuppTypeID,SuppTypeName=isnull(b.Name,'SIN ASIGNAR'),
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.DaysExp,a.DaysFin,a.CityID,
			CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvinceID=isnull(d.ProvinceID,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR'),
			a.Gln,a.GlnActive,a.ATypeID,ATypeName=isnull(z.Name,'SIN ASIGNAR')
			From [pur].[Suppliers] a
			Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[InscGciasTypes] g On a.GciaTypeID=g.GciaTypeID
			Left Outer Join [snt].[AgentTypes] z On a.ATypeID=z.ATypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.SupplierID In 
					(Select SupplierID From [pur].[vInvTypeSupp] Where InvTypeID=@InvTypeID))
				and (@SuppTypeID=0 or @SuppTypeID=a.SuppTypeID or (@SuppTypeID=100 and b.Name Is Null))
				and (@ATypeID=0 or @ATypeID=a.ATypeID or (@ATypeID=100 and z.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID='' or @ProvinceID=d.ProvinceID or (@ProvinceID='ZZ' and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=100 and g.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO




