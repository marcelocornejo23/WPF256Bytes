IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsAdjustmentsPosDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsAdjustmentsPosDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsAdjustmentsPosDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsAdjustmentsPosDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsAdjustmentsPos]
GO

Create Or Alter Procedure [sto].[uspGetDocsAdjustmentsPosDetail]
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
			UnitItem=0,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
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
			c.UnitItem,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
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
			UnitItem=UnitPack,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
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

Create Or Alter Procedure [sto].[uspGetDocsAdjustmentsPosDPacks]
(
	@DocID int,@PackID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
			Left Outer Join [pro].[ProdPackSerials] p On a.PackID=p.PackID
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On p.SerialID=c.SerialID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocID=@DocID and a.PackID=@PackID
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

Create Or Alter Procedure [sto].[uspUpdDocsAdjustmentsPosDetail]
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
			Delete y From [sto].[AdjustmentsPosDetail] y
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

			Update [sto].[AdjustmentsPosDetail]
				Set Item=z.Item,Quantity=z.Quantity
				From [sto].[AdjustmentsPosDetail] y,
				(Select DocID=@DocID,Item=x.Item,PackID=x.PackID,
					ProductID=x.ProductID,BatchID=x.BatchID,
					SerialID=x.SerialID,
					StockID=x.StockID,WarehID=x.WarehID,
					Quantity=x.Quantity
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						SerialID int,StockID int,WarehID int,
						Quantity int) x) z
				Where y.DocID=z.DocID
					and y.PackID=z.PackID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
					and y.StockID=z.StockID
					and y.WarehID=z.WarehID
					and y.SerialID=z.SerialID

			Insert Into [sto].[AdjustmentsPosDetail]
				(DocID,Item,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,Quantity)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.StockID,x.WarehID,x.SerialID,x.Quantity
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int,Quantity int) x
					Left Outer Join [sto].[AdjustmentsPosDetail] y On @DocID=y.DocID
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


Create Or Alter Procedure [sto].[uspAddDocsAdjustmentsPos]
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
			Insert Into [sto].[AdjustmentsPos]
				(StockID,WarehID,DocDate,DocCauseID,Note,CreUser)
				Select StockID,WarehID,DocDate,DocCauseID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WarehID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsAdjustmentsPosDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspUpdDocsAdjustmentsPos]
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
			Update [sto].[AdjustmentsPos]
				Set StockID=x.StockID,WarehID=x.WarehID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[AdjustmentsPos] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WarehID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsAdjustmentsPosDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspDelDocsAdjustmentsPos] 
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
		Delete From [sto].[AdjustmentsPos]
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

Create Or Alter Procedure [sto].[uspGetDocsAdjustmentsPos] 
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
		Set @Souser='[sto].[vDopAdjustmentsPos]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosAdjustmentsPos]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocAdjustmentsPos]'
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

Create Or Alter Procedure [sto].[uspActDocsAdjustmentsPos] 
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
		Update [sto].[AdjustmentsPos] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[AdjustmentsPos]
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
