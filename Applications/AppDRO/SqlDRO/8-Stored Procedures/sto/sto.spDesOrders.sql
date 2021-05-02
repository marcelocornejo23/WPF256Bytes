IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsDesOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsDesOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDesOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDesOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsDesOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsDesOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsDesOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsDesOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDesOrders]
GO

Create Or Alter Procedure [sto].[uspGetDocsDesOrdersDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.QtyRet,a.QtyDes
			From [sto].[DesOrdersDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.Item,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.QtyRet,a.QtyDes
			From [sto].[DesOrdersDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.QtyRet,a.QtyDes
			From [sto].[DesOrdersDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdPacks] c On a.PackID=c.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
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

Create Or Alter Procedure [sto].[uspUpdDocsDesOrdersDetail]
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
			Delete y From [sto].[DesOrdersDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int) z
					On y.DocID=@DocID
					and y.PackID=z.PackID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
					and y.StockID=z.StockID
					and y.WarehID=z.WarehID
					and y.SerialID=z.SerialID
				Where DocID=@DocID and z.ProductID is null

			Update [sto].[DesOrdersDetail]
				Set Item=z.Item,QtyRet=z.QtyRet,QtyDes=z.QtyDes
				From [sto].[DesOrdersDetail] y,
				(Select DocID=@DocID,Item=x.Item,PackID=x.PackID,
					ProductID=x.ProductID,BatchID=x.BatchID,
					SerialID=x.SerialID,
					StockID=x.StockID,WarehID=x.WarehID,
					QtyRet=x.QtyRet,QtyDes=x.QtyDes
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						SerialID int,StockID int,WarehID int,
						QtyRet int,QtyDes int) x) z
				Where y.DocID=z.DocID
					and y.PackID=z.PackID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
					and y.StockID=z.StockID
					and y.WarehID=z.WarehID
					and y.SerialID=z.SerialID

			Insert Into [sto].[DesOrdersDetail]
				(DocID,Item,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,QtyRet,QtyDes)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.StockID,x.WarehID,x.SerialID,x.QtyRet,x.QtyDes
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int,QtyRet int,QtyDes int) x
					Left Outer Join [sto].[DesOrdersDetail] y On @DocID=y.DocID
						and x.PackID=y.PackID and x.ProductID=y.ProductID
						and x.BatchID=y.BatchID and x.StockID=y.StockID
						and x.WarehID=y.WarehID and x.SerialID=y.SerialID
					Where y.ProductID is null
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


Create Or Alter Procedure [sto].[uspAddDocsDesOrders]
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
			Insert Into [sto].[DesOrders]
				(StockID,WarehID,EventTypeID,DocDate,DocCauseID,Priority,Note,CreUser)
				Select StockID,WarehID,EventTypeID,DocDate,DocCauseID,Priority,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WarehID int,EventTypeID int,DocCauseID int,
						Priority int,DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsDesOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspUpdDocsDesOrders]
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
			Update [sto].[DesOrders]
				Set StockID=x.StockID,WarehID=x.WarehID,EventTypeID=x.EventTypeID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					Priority=x.Priority,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[DesOrders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WarehID int,EventTypeID int,DocCauseID int,
						Priority int,DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsDesOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspDelDocsDesOrders] 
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
		Delete From [sto].[DesOrders]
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

Create Or Alter Procedure [sto].[uspGetDocsDesOrders] 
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
		Set @Souser='[sto].[vDopDesOrders]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosDesOrders]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocDesOrders]'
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

Create Or Alter Procedure [sto].[uspActDocsDesOrders] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sto].[DesOrders] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[DesOrders]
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
