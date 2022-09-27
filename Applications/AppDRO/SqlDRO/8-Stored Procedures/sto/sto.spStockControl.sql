Create Or Alter Procedure [sto].[uspGetStockControl] 
(
	@StockID int,@WarehID int,
	@ProductID int,@CTempID int,
	@UserLog varchar(20)
)
--Exec [sto].[uspGetStockControl]  1,5,37370,0,'MC'
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.StockID,a.StockName,a.WarehID,a.WarehName,a.CTempID,a.CTempName,
			a.ProductID,a.ProductName,a.Detail,a.BatchID,a.BatchName,a.VtoDate,
			a.SerialID,a.TraceCode,a.LabelCode,Serialized=1,a.Active,a.UnitItem
			From [pro].[vProdSerials] a
			Where a.StockID=@StockID 
				and a.WarehID=@WarehID
				and a.Active=1
				and (@ProductID=0 or a.ProductID=@ProductID)
				and (@CTempID=0 or a.CTempID=@CTempID)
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

Create Or Alter Procedure [sto].[uspGetDocsStockControlDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,
			a.StockID,StockName=isnull(b.Name,''),
			a.WarehID,WarehName=isnull(c.Name,''),
			a.ProductID,ProductName=isnull(d.Name,''),
			Detail=isnull(d.detail,''),BarCode=isnull(d.BarCode,''),
			a.BatchID,Batch=isnull(e.Batch,''),VtoDate=e.VtoDate,
			a.SerialID,TraceCode=isnull(f.TraceCode,''),
			a.PackID,LabelPack=isnull(g.LabelCode,''),
			a.LabelCode,a.Quantity,a.Active,a.Incidence,a.Loss
			From [sto].[StockControlDetail] a
			Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
			Left Outer Join [sto].[Warehouses] c On a.WarehID=c.WarehID
			Left Outer Join [pro].[Products] d On a.ProductID=d.ProductID
			Left Outer Join [pro].[Batchs] e On a.BatchID=e.BatchID
			Left Outer Join [pro].[ProdSerials] f On a.SerialID=f.SerialID
			Left Outer Join [pro].[ProdPacks] g On a.PackID=g.PackID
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

Create Or Alter Procedure [sto].[uspUpdDocsStockControlDetail]
(
	@XmlPathCont varchar(100),@XmlPathFalt varchar(100),
	@XmlCollection nvarchar(max),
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
			Delete [sto].[StockControlDetail] Where DocID=@DocID
			Insert Into [sto].[StockControlDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,LabelCode,
					StockID,WarehID,Quantity,Active,Incidence,Loss)
				Select @DocID,PackID,ProductID,BatchID,SerialID,LabelCode,
					StockID,WarehID,Quantity,Active,Incidence,Loss=0
					From OpenXml (@iDoc,@XmlPathCont,2) 
					With (PackID int,ProductID int,BatchID int,
						SerialID int,LabelCode varchar(100),
						StockID int,WarehID int,Quantity int,
						Active bit,Incidence bit) x
				Union
				Select @DocID,PackID,ProductID,BatchID,SerialID,LabelCode,
					StockID,WarehID,Quantity,Active,Incidence,Loss=1
					From OpenXml (@iDoc,@XmlPathFalt,2) 
					With (PackID int,ProductID int,BatchID int,
						SerialID int,LabelCode varchar(100),
						StockID int,WarehID int,Quantity int,
						Active bit,Incidence bit) x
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

Create Or Alter Procedure [sto].[uspAddDocsStockControl]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathCont varchar(100),@XmlPathFalt varchar(100),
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
			Insert Into [sto].[StockControl]
				(DocDate,StockID,WarehID,CTempID,ProductID,Note,CreUser)
				Select DocDate,StockID,WarehID,CTempID,ProductID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WarehID int,CTempID int,ProductID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsStockControlDetail] @XmlPathCont,@XmlPathFalt,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspUpdDocsStockControl]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathCont varchar(100),@XmlPathFalt varchar(100),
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
			Update [sto].[StockControl]
				Set StockID=x.StockID,WarehID=x.WarehID,
					DocDate=x.DocDate,CTempID=x.CTempID,
					ProductID=x.ProductID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[StockControl] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WarehID int,CTempID int,ProductID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1)) x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsStockControlDetail] @XmlPathCont,@XmlPathFalt,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspDelDocsStockControl] 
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
		Delete From [sto].[StockControl]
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

Create Or Alter Procedure [sto].[uspGetDocsStockControl] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Source='[sto].[vDocStockControl]'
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
