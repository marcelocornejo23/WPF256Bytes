IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsLossesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsLossesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsLossesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsLossesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsLosses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsLosses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsLosses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsLosses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsLosses]
GO

Create Or Alter Procedure [sto].[uspGetDocsLossesDetail]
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
			UnitItem=0,a.Quantity,a.SNTInf,
			TransNum=0
			From [sto].[LossesDetail] a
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
			c.UnitItem,a.Quantity,a.SNTInf,
			TransNum=isnull(z.TransNum,0)
			From [sto].[LossesDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Left Outer Join [sto].[Transactions] z On z.Doc='PE'
				and a.DocID=z.DocID and a.SerialID=z.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity,a.SNTInf,
			TransNum=isnull(z.TransNum,0)
			From [sto].[LossesDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdPacks] c On a.PackID=c.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Left Outer Join [sto].[Transactions] z On z.Doc='PE'
				and a.DocID=z.DocID and a.SerialID=z.SerialID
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

Create Or Alter Procedure [sto].[uspUpdDocsLossesDetail]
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
			Delete y From [sto].[LossesDetail] y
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

			Update [sto].[LossesDetail]
				Set Item=z.Item,Quantity=z.Quantity,
					SNTInf=z.SNTInf
				From [sto].[LossesDetail] y,
				(Select DocID=@DocID,Item=x.Item,PackID=x.PackID,
					ProductID=x.ProductID,BatchID=x.BatchID,
					SerialID=x.SerialID,
					StockID=x.StockID,WarehID=x.WarehID,
					Quantity=x.Quantity,
					SNTInf=x.SNTInf
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						SerialID int,StockID int,WarehID int,
						Quantity int,SNTInf bit) x) z
				Where y.DocID=z.DocID
					and y.PackID=z.PackID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
					and y.StockID=z.StockID
					and y.WarehID=z.WarehID
					and y.SerialID=z.SerialID

			Insert Into [sto].[LossesDetail]
				(DocID,Item,PackID,ProductID,BatchID,StockID,WarehID,
					SerialID,Quantity,SNTInf)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.StockID,x.WarehID,x.SerialID,x.Quantity,
					X.SNTInf
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						StockID int,WarehID int,SerialID int,
						Quantity int,SNTInf bit) x
					Left Outer Join [sto].[LossesDetail] y On @DocID=y.DocID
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

Create Or Alter Procedure [sto].[uspAddDocsLosses]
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
			Insert Into [sto].[Losses]
				(StockID,EventTypeID,DocDate,DocCauseID,Note,CreUser)
				Select StockID,EventTypeID,DocDate,DocCauseID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,EventTypeID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsLossesDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspUpdDocsLosses]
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
			Update [sto].[Losses]
				Set StockID=x.StockID,EventTypeID=x.EventTypeID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[Losses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,EventTypeID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsLossesDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sto].[uspDelDocsLosses] 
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
		Delete From [sto].[Losses]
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

Create Or Alter Procedure [sto].[uspGetDocsLosses] 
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
		Set @Souser='[sto].[vDopLosses]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosLosses]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocLosses]'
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

Create Or Alter Procedure [sto].[uspActDocsLosses] 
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
		Update [sto].[Losses] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Losses]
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
