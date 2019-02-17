IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsAdjustmentsNegDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsAdjustmentsNegDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsAdjustmentsNeg]
GO

Create Procedure [sto].[uspGetDocsAdjustmentsNegDetail]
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
			UnitItem=0,a.QtyNeg,a.QtyPos
			From [sto].[AdjustmentsNegDetail] a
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
			c.UnitItem,a.QtyNeg,a.QtyPos
			From [sto].[AdjustmentsNegDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.QtyNeg,a.QtyPos
			From [sto].[AdjustmentsNegDetail] a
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

Create Procedure [sto].[uspUpdDocsAdjustmentsNegDetail]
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
			Delete From [sto].[AdjustmentsNegDetail] 
				Where DocID=@DocID
			Insert Into [sto].[AdjustmentsNegDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,QtyNeg,QtyPos)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.QtyNeg,x.QtyPos
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,QtyNeg int,QtyPos int) x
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

Create Procedure [sto].[uspGetAdjustmentsNeg]
As
Begin
	Select docid,stockid,stockname,warehid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocAdjustmentsNeg]
End	
GO

Create Procedure [sto].[uspAddDocsAdjustmentsNeg]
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
			Insert Into [sto].[AdjustmentsNeg]
				(StockID,WareHID,DocDate,DocCauseID,Note,CreUser)
				Select StockID,WareHID,DocDate,DocCauseID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WareHID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsAdjustmentsNegDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspUpdDocsAdjustmentsNeg]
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
			Update [sto].[AdjustmentsNeg]
				Set StockID=x.StockID,WareHID=x.WareHID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[AdjustmentsNeg] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WareHID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsAdjustmentsNegDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsAdjustmentsNeg] 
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
		Delete From [sto].[AdjustmentsNeg]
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

Create Procedure [sto].[uspGetDocsAdjustmentsNeg] 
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
		Set @Souser='[sto].[vDopAdjustmentsNeg]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosAdjustmentsNeg]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocAdjustmentsNeg]'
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

Create Procedure [sto].[uspActDocsAdjustmentsNeg] 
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
		Update [sto].[AdjustmentsNeg] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[AdjustmentsNeg]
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
	OBJECT_ID(N'[sto].[uspUpdDocsAdjustmentsPosDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsAdjustmentsPosDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsAdjustmentsPosDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsAdjustmentsPosDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetAdjustmentsPos]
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

Create Procedure [sto].[uspGetDocsAdjustmentsPosDetail]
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
			UnitItem=0,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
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
			c.UnitItem,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity
			From [sto].[AdjustmentsPosDetail] a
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

Create Procedure [sto].[uspUpdDocsAdjustmentsPosDetail]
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
			Delete From [sto].[AdjustmentsPosDetail] 
				Where DocID=@DocID
			Insert Into [sto].[AdjustmentsPosDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,Quantity)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.Quantity
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,Quantity int) x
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

Create Procedure [sto].[uspGetAdjustmentsPos]
As
Begin
	Select docid,stockid,stockname,warehid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocAdjustmentsPos]
End	
GO

Create Procedure [sto].[uspAddDocsAdjustmentsPos]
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
				(StockID,WareHID,DocDate,DocCauseID,Note,CreUser)
				Select StockID,WareHID,DocDate,DocCauseID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WareHID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsAdjustmentsPosDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspUpdDocsAdjustmentsPos]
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
				Set StockID=x.StockID,WareHID=x.WareHID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[AdjustmentsPos] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WareHID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsAdjustmentsPosDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsAdjustmentsPos] 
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

Create Procedure [sto].[uspGetDocsAdjustmentsPos] 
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

Create Procedure [sto].[uspActDocsAdjustmentsPos] 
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
		Update [sto].[AdjustmentsPos] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsDesOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsDesOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDesOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDesOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDesOrders]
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

Create Procedure [sto].[uspGetDocsDesOrdersDetail]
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
			UnitItem=0,a.QtyRet,a.QtyDes
			From [sto].[DesOrdersDetail] a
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
			c.UnitItem,a.QtyRet,a.QtyDes
			From [sto].[DesOrdersDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.QtyRet,a.QtyDes
			From [sto].[DesOrdersDetail] a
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

Create Procedure [sto].[uspUpdDocsDesOrdersDetail]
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
			Delete From [sto].[DesOrdersDetail] 
				Where DocID=@DocID
			Insert Into [sto].[DesOrdersDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,QtyRet,QtyDes)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.QtyRet,x.QtyDes
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,QtyRet int,QtyDes int) x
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

Create Procedure [sto].[uspGetDesOrders]
As
Begin
	Select docid,stockid,stockname,warehid,eventtypeid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocDesOrders]
End	
GO

Create Procedure [sto].[uspAddDocsDesOrders]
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
				(StockID,WareHID,EventTypeID,DocDate,DocCauseID,Note,CreUser)
				Select StockID,WareHID,EventTypeID,DocDate,DocCauseID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WareHID int,EventTypeID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsDesOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspUpdDocsDesOrders]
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
				Set StockID=x.StockID,WareHID=x.WareHID,EventTypeID=x.EventTypeID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[DesOrders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WareHID int,EventTypeID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsDesOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsDesOrders] 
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

Create Procedure [sto].[uspGetDocsDesOrders] 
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

Create Procedure [sto].[uspActDocsDesOrders] 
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
		Update [sto].[DesOrders] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsDestructionsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsDestructionsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDestructionsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDestructionsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDestructions]
GO

Create Procedure [sto].[uspGetDocsDestructionsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.Quantity,a.SNTInf
			From [sto].[DestructionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.Quantity,a.SNTInf
			From [sto].[DestructionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity,a.SNTInf
			From [sto].[DestructionsDetail] a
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


Create Procedure [sto].[uspUpdDocsDestructionsDetail]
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
			Delete From [sto].[DestructionsDetail] 
				Where DocID=@DocID
			Insert Into [sto].[DestructionsDetail]
				(DocID,PackID,ProductID,BatchID,WareHID,
					SerialID,Quantity,SNTInf,OrdID)
				Select @DocID,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.Quantity,x.SNTInf,x.OrdID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,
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

Create Procedure [sto].[uspGetDestructions]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [sto].[vDocDestructions]
End	
GO

Create Procedure [sto].[uspAddDocsDestructions]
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
			Insert Into [sto].[Destructions]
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
			Exec [sto].[uspUpdDocsDestructionsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsDestructions] 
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
		Delete From [sto].[Destructions]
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

Create Procedure [sto].[uspGetDocsDestructions] 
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
		Set @Souser='[sto].[vDopDestructions]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosDestructions]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocDestructions]'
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

Create Procedure [sto].[uspActDocsDestructions] 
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
		Update [sto].[Destructions] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Destructions]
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
	OBJECT_ID(N'[sto].[uspGetDocsSerialsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsSerialsDetail]
GO

Create Procedure [sto].[uspGetDocsSerialsDetail]
	(
		@Doc char(2),@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @Doc='IC' or @Doc='IN'
			Select a.DocID,a.WareHID,WareHName=isnull(b.Name,''),
				a.ProductID,c.ProductName,c.Detail,
				a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
				a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
				Quantity=case when a.Quantity<0 then a.Quantity*-1 
					else a.Quantity end,a.SNTInf,a.TransNum,
				a.PackID,PackCode=isnull(d.LabelCode,'')
				From [sto].[Movements] a
				Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
				Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
				Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
				Where a.Ing=@Doc and a.IngID=@DocID and a.SerialID<>0
		Else
			Select a.DocID,a.WareHID,WareHName=isnull(b.Name,''),
				a.ProductID,c.ProductName,c.Detail,
				a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
				a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
				Quantity=case when a.Quantity<0 then a.Quantity*-1 
					else a.Quantity end,a.SNTInf,a.TransNum,
				a.PackID,PackCode=isnull(d.LabelCode,'')
				From [sto].[Movements] a
				Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
				Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
				Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
				Where a.Doc=@Doc and a.DocID=@DocID and a.SerialID<>0
					and case when a.Doc in ('AN','TR','OT','OD') and a.Quantity<0 
					then 0 else 1 end=1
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
	OBJECT_ID(N'[sto].[uspUpdDocsInventoriesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsInventoriesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsInventoriesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsInventoriesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsInventories]
GO

Create Procedure [sto].[uspGetDocsInventoriesDetail]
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
			a.QtyInv,a.QtySer,
			a.Controlled,a.ConUser,a.ConDate,a.Retained,
			a.SNTInf,a.Serialized,a.Labelled
			From [sto].[InventoriesDetail] a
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

Create Procedure [sto].[uspUpdDocsInventoriesDetail]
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
			Delete From [sto].[InventoriesDetail] 
				Where DocID=@DocID
			Insert Into [sto].[InventoriesDetail]
				(DocID,WareHID,Item,ProductID,BatchID,QtyInv,QtySer,
					SNTInf,Serialized,Labelled)
				Select @DocID,x.WareHID,x.Item,
					x.ProductID,x.BatchID,x.QtyInv,x.QtySer,
					x.SNTInf,x.Serialized,x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WareHID int,Item int,ProductID int,
						BatchID int,QtyInv int,QtySer int,
						SNTInf bit,Serialized bit,Labelled bit) x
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

Create Procedure [sto].[uspGetInventories]
As
Begin
	Select docid,docdate,stockid,stockname,
		laboratoryid,laboratoryname,
		stdid,detour,complaint,ticket
		From [sto].[vDocInventories]
End	
GO

Create Procedure [sto].[uspAddDocsInventories]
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
			Insert Into [sto].[Inventories]
				(StockID,LaboratoryID,DocDate,Note,CreUser)
				Select StockID,LaboratoryID,DocDate,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,LaboratoryID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsInventoriesDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspUpdDocsInventories]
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
			Update [sto].[Inventories]
				Set StockID=x.StockID,LaboratoryID=x.LaboratoryID,
					DocDate=x.DocDate,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[Inventories] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,LaboratoryID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsInventoriesDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsInventories] 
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
		Delete From [sto].[Inventories]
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

Create Procedure [sto].[uspGetDocsInventories] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('serialid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[sto].[vDopInventories] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocInventories]'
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

Create Procedure [sto].[uspActDocsInventories] 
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
		Update [sto].[Inventories] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Inventories]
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
	OBJECT_ID(N'[sto].[uspUpdDocsLossesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsLossesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsLossesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsLossesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetLosses]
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

Create Procedure [sto].[uspGetDocsLossesDetail]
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
			From [sto].[LossesDetail] a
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
			From [sto].[LossesDetail] a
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
			From [sto].[LossesDetail] a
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

Create Procedure [sto].[uspUpdDocsLossesDetail]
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
			Delete From [sto].[LossesDetail] 
				Where DocID=@DocID
			Insert Into [sto].[LossesDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,Quantity,SNTInf)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.Quantity,x.SNTInf
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,Quantity int,SNTInf bit) x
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

Create Procedure [sto].[uspGetLosses]
As
Begin
	Select docid,stockid,stockname,eventtypeid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocLosses]
End	
GO

Create Procedure [sto].[uspAddDocsLosses]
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
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
		If @idoc is not null Exec sp_xml_removedocument @idoc
	End Catch
End
Return @Flag
GO

Create Procedure [sto].[uspUpdDocsLosses]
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
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sto].[uspDelDocsLosses] 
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

Create Procedure [sto].[uspGetDocsLosses] 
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

Create Procedure [sto].[uspActDocsLosses] 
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
		Update [sto].[Losses] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetStocks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetStocks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddCrudStocks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddCrudStocks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdCrudStocks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdCrudStocks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelCrudStocks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelCrudStocks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActCrudStocks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActCrudStocks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetCrudStocks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetCrudStocks]
GO


Create Procedure [sto].[uspGetStocks]
As
Begin
	Select StockID,Name,Active
		From [sto].[Stocks]
		Where Enabled=1
End	
GO

Create Procedure [sto].[uspAddCrudStocks]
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
			Insert Into [sto].[Stocks]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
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

Create Procedure [sto].[uspUpdCrudStocks]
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
			Update [sto].[Stocks]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[Stocks] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,Name char(30),Active bit) x
				Where a.StockID=x.StockID	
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

Create Procedure [sto].[uspDelCrudStocks] 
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
		Delete From [sto].[Stocks]
			Where StockID In (Select StockID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int))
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

Create Procedure [sto].[uspActCrudStocks] 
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
		Update [sto].[Stocks] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Stocks]
			Where StockID In (Select StockID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int))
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

Create Procedure [sto].[uspGetCrudStocks] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sto].[Stocks]'
		Set @Columns='StockID,name,active,enabled,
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
	OBJECT_ID(N'[sto].[uspUpdDocsTransfersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsTransfersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsTransfersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsTransfersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsTransfers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsTransfers]
GO

Create Procedure [sto].[uspGetDocsTransfersDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.Quantity
			From [sto].[TransfersDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.StockID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.Quantity
			From [sto].[TransfersDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.StockID,a.Item,a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity
			From [sto].[TransfersDetail] a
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

Create Procedure [sto].[uspUpdDocsTransfersDetail]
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
			Delete From [sto].[TransfersDetail] 
				Where DocID=@DocID
			Insert Into [sto].[TransfersDetail]
				(DocID,Item,PackID,ProductID,BatchID,WareHID,
					SerialID,Quantity)
				Select @DocID,x.Item,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.Quantity
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,Quantity int) x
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

Create Procedure [sto].[uspGetTransfers]
As
Begin
	Select docid,stockid,stockname,warehid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocTransfers]
End	
GO

Create Procedure [sto].[uspAddDocsTransfers]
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
			Insert Into [sto].[Transfers]
				(StockID,WareHID,DocDate,DocCauseID,Note,CreUser)
				Select StockID,WareHID,DocDate,DocCauseID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,WareHID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsTransfersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspUpdDocsTransfers]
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
			Update [sto].[Transfers]
				Set StockID=x.StockID,WareHID=x.WareHID,
					DocDate=x.DocDate,DocCauseID=x.DocCauseID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[Transfers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WareHID int,DocCauseID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsTransfersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsTransfers] 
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
		Delete From [sto].[Transfers]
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

Create Procedure [sto].[uspGetDocsTransfers] 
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
		Set @Souser='[sto].[vDopTransfers]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosTransfers]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocTransfers]'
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

Create Procedure [sto].[uspActDocsTransfers] 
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
		Update [sto].[Transfers] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Transfers]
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
	OBJECT_ID(N'[sto].[uspGetWareHousesStock]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWareHousesStock]
GO

Create Procedure [sto].[uspGetWareHousesStock]
	(
		@SearchText varchar(100),@SearchByID bit,
		@StockID int,@ProductID int,@BatchID int,
		@UserLog varchar(20)
	)
As
-- Exec [sto].[uspGetWareHousesStock] '4',1,0,0,0,'marcelo'
-- Exec [sto].[uspGetWareHousesStock] '',0,1,3195,2010,'marcelo'
Begin
	Begin Try
		If @SearchByID=1
			Select a.WareHID,a.Name,a.OrdNum,QtyDisp=case 
				when a.WareHID=01 then b.WStoCon
				when a.WareHID=02 then b.WStoEti
				when a.WareHID=03 then b.WStoSer
				when a.WareHID=04 then b.WStoSnt
				when a.WareHID=05 then b.WStoRep
				when a.WareHID=06 then b.WStoRev
				when a.WareHID=07 then b.WStoMan
				when a.WareHID=08 then b.WStoAut
				when a.WareHID=09 then b.WRetDev
				when a.WareHID=10 then b.WRetSnv
				when a.WareHID=11 then b.WRetDec
				when a.WareHID=12 then b.WRetDes
				when a.WareHID=13 then b.WRetFal
				when a.WareHID=14 then b.WRetIng
				when a.WareHID=15 then b.WRetRdv
				when a.WareHID=16 then b.WRetSnt
				end
				From [sto].[WareHouses] a
				Left Outer Join [sto].[ProductBatchs] b
					On b.StockID=@StockID and b.ProductID=@ProductID
						and b.BatchID=@BatchID
				Where WareHID=Convert(int,@SearchText)
		Else
			Select a.WareHID,a.Name,a.OrdNum,QtyDisp=case 
				when a.WareHID=01 then b.WStoCon
				when a.WareHID=02 then b.WStoEti
				when a.WareHID=03 then b.WStoSer
				when a.WareHID=04 then b.WStoSnt
				when a.WareHID=05 then b.WStoRep
				when a.WareHID=06 then b.WStoRev
				when a.WareHID=07 then b.WStoMan
				when a.WareHID=08 then b.WStoAut
				when a.WareHID=09 then b.WRetDev
				when a.WareHID=10 then b.WRetSnv
				when a.WareHID=11 then b.WRetDec
				when a.WareHID=12 then b.WRetDes
				when a.WareHID=13 then b.WRetFal
				when a.WareHID=14 then b.WRetIng
				when a.WareHID=15 then b.WRetRdv
				when a.WareHID=16 then b.WRetSnt
				end
				From [sto].[WareHouses] a
				Left Outer Join [sto].[ProductBatchs] b
					On b.StockID=@StockID and b.ProductID=@ProductID
						and b.BatchID=@BatchID
				Where case 
					when a.WareHID=01 then b.WStoCon
					when a.WareHID=02 then b.WStoEti
					when a.WareHID=03 then b.WStoSer
					when a.WareHID=04 then b.WStoSnt
					when a.WareHID=05 then b.WStoRep
					when a.WareHID=06 then b.WStoRev
					when a.WareHID=07 then b.WStoMan
					when a.WareHID=08 then b.WStoAut
					when a.WareHID=09 then b.WRetDev
					when a.WareHID=10 then b.WRetSnv
					when a.WareHID=11 then b.WRetDec
					when a.WareHID=12 then b.WRetDes
					when a.WareHID=13 then b.WRetFal
					when a.WareHID=14 then b.WRetIng
					when a.WareHID=15 then b.WRetRdv
					when a.WareHID=16 then b.WRetSnt
					end>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetCrudWareHouses]
GO

Create Procedure [sto].[uspGetWareHouses]
As
Begin
	Select WareHID,Name,OrdNum
		From [sto].[WareHouses]
End	
GO

Create Procedure [sto].[uspAddCrudWareHouses]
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
			Insert Into [sto].[WareHouses]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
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

Create Procedure [sto].[uspUpdCrudWareHouses]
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
			Update [sto].[WareHouses]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[WareHouses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (WareHID int,Name varchar(50)) x
				Where a.WareHID=x.WareHID	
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

Create Procedure [sto].[uspDelCrudWareHouses] 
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
		Delete From [sto].[WareHouses]
			Where WareHID In (Select WareHID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (WareHID int))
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

Create Procedure [sto].[uspGetCrudWareHouses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sto].[WareHouses]'
		Set @Columns='WareHID,name,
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
	OBJECT_ID(N'[sto].[uspRepStockExpsPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockExpsPro]
GO
Create Procedure [sto].[uspRepStockExpsPro]
(
	@ExpIni char(4),@ExpEnd char(4),
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=d.Name,a.WareHID,WareHName=e.Name,
			a.ProductID,ProductName=b.Name,Detail=b.Detail,
			c.ExpDate,Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where c.ExpDate>=@ExpIni and c.ExpDate<=@ExpEnd
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,
			b.Name,b.Detail,c.ExpDate,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockExpsSer]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockExpsSer]
GO
Create Procedure [sto].[uspRepStockExpsSer]
(
	@ExpIni char(4),@ExpEnd char(4),
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=d.Name,a.WareHID,WareHName=e.Name,
			a.ProductID,ProductName=b.Name,Detail=b.Detail,
			c.ExpDate,a.TraceCode,Units=a.UnitItem,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [pro].[ProdSerials] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where a.Active=1
			and c.ExpDate>=@ExpIni and c.ExpDate<=@ExpEnd
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS(SELECT 1 from sys.views where name='vStockMovProdB' and type='v')
	DROP VIEW [sto].[vStockMovProdB]
GO
Create View [sto].[vStockMovProdB]
As
	Select a.UpdDate,a.Doc,a.DocID,a.StockID,a.WareHID,
		StockName=isnull(b.Name,''),WareHName=isnull(c.Name,''),
		a.ProductID,a.BatchID,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		BatchName=isnull(f.Batch,''),ExpDate=isnull(f.ExpDate,''),
		Quantity=SUM(a.Quantity),
	DocLet=case 
		when a.Doc='IC' then dk.DocLet
		when a.Doc='RV' then do.DocLet
		when a.Doc='FV' then dp.DocLet
		when a.Doc='DV' then dl.DocLet
		when a.Doc='ID' then dm.DocLet
		when a.Doc='RD' then dn.DocLet
		else '' end,
	DocTip=case 
		when a.Doc='IC' then dk.DocTip
		when a.Doc='RV' then do.DocTip
		when a.Doc='FV' then dp.DocTip
		when a.Doc='DV' then dl.DocTip
		when a.Doc='ID' then dm.DocTip
		when a.Doc='RD' then dn.DocTip
		else '' end,
	DocPto=case 
		when a.Doc='IC' then dk.DocPto
		when a.Doc='RV' then do.DocPto
		when a.Doc='FV' then dp.DocPto
		when a.Doc='DV' then dl.DocPto
		when a.Doc='ID' then dm.DocPto
		when a.Doc='RD' then dn.DocPto
		else 0 end,
	DocNum=case 
		when a.Doc='IC' then dk.DocNum
		when a.Doc='RV' then do.DocNum
		when a.Doc='FV' then dp.DocNum
		when a.Doc='DV' then dl.DocNum
		when a.Doc='ID' then dm.DocNum
		when a.Doc='RD' then dn.DocNum
		else 0 end,
	EntityID=case 
		when a.Doc='IC' then dk.EntityID
		when a.Doc='RV' then do.EntityID
		when a.Doc='FV' then dp.EntityID
		when a.Doc='DC' then di.EntityID
		when a.Doc='OD' then dj.EntityID
		when a.Doc='DV' then dl.EntityID
		when a.Doc='ID' then dm.EntityID
		when a.Doc='RD' then dn.EntityID
		else 0 end,
	EntityName=case 
		when a.Doc='IC' then dk.EntityName
		when a.Doc='RV' then do.EntityName
		when a.Doc='FV' then dp.EntityName
		when a.Doc='DC' then di.EntityName
		when a.Doc='OD' then dj.EntityName
		when a.Doc='DV' then dl.EntityName
		when a.Doc='ID' then dm.EntityName
		when a.Doc='RD' then dn.EntityName
		else '' end,
	LogAgentID=case 
		when a.Doc='IC' then dk.LogAgentID
		when a.Doc='RV' then do.LogAgentID
		when a.Doc='FV' then dp.LogAgentID
		when a.Doc='DC' then di.LogAgentID
		when a.Doc='OD' then dj.LogAgentID
		when a.Doc='DV' then dl.LogAgentID
		when a.Doc='ID' then dm.LogAgentID
		when a.Doc='RD' then dn.LogAgentID
		else 0 end,
	LogAgentName=case 
		when a.Doc='IC' then dk.LogAgentName
		when a.Doc='RV' then do.LogAgentName
		when a.Doc='FV' then dp.LogAgentName
		when a.Doc='DC' then di.LogAgentName
		when a.Doc='OD' then dj.LogAgentName
		when a.Doc='DV' then dl.LogAgentName
		when a.Doc='ID' then dm.LogAgentName
		when a.Doc='RD' then dn.LogAgentName
		else '' end,
	UpdUser=case 
		when a.Doc='IC' then dk.UpdUser
		when a.Doc='RV' then do.UpdUser
		when a.Doc='FV' then dp.UpdUser
		when a.Doc='DC' then di.UpdUser
		when a.Doc='OD' then dj.UpdUser
		when a.Doc='DV' then dl.UpdUser
		when a.Doc='ID' then dm.UpdUser
		when a.Doc='RD' then dn.UpdUser
		when a.Doc='AN' then da.UpdUser
		when a.Doc='AP' then db.UpdUser
		when a.Doc='OT' then dc.UpdUser
		when a.Doc='DE' then dd.UpdUser
		when a.Doc='IN' then de.UpdUser
		when a.Doc='PE' then df.UpdUser
		when a.Doc='OS' then dg.UpdUser
		when a.Doc='TR' then dh.UpdUser
		else '' end
	From [sto].[Movements] a
	Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
	Left Outer Join [sto].[WareHouses] c On a.WareHID=c.WareHID
	Left Outer Join [pro].[Products] e On a.ProductID=e.ProductID
	Left Outer Join [pro].[Batchs] f On a.BatchID=f.BatchID
	Left Outer Join [sto].[AdjustmentsNeg] da On a.Doc='AN' and a.DocID=da.DocID
	Left Outer Join [sto].[AdjustmentsPos] db On a.Doc='AP' and a.DocID=db.DocID
	Left Outer Join [sto].[DesOrders] dc On a.Doc='OT' and a.DocID=dc.DocID
	Left Outer Join [sto].[Destructions] dd On a.Doc='DE' and a.DocID=dd.DocID
	Left Outer Join [sto].[Inventories] de On a.Doc='IN' and a.DocID=de.DocID
	Left Outer Join [sto].[Losses] df On a.Doc='PE' and a.DocID=df.DocID
	--Left Outer Join [sto].[SerOrders] dg On a.Doc='OS' and a.DocID=dg.DocID
	Left Outer Join [sto].[Transfers] dh On a.Doc='TR' and a.DocID=dh.DocID
	Left Outer Join [pur].[vDevolutionsSto] di On a.Doc='DC' and a.DocID=di.DocID
	Left Outer Join [pur].[vDevOrdersSto] dj On a.Doc='OD' and a.DocID=dj.DocID
	Left Outer Join [pur].[vReceivingsSto] dk On a.Doc='IC' and a.DocID=dk.DocID
	Left Outer Join [sal].[vDevolutionsSto] dl On a.Doc='DV' and a.DocID=dl.DocID
	Left Outer Join [sal].[vDevReceivingsSto] dm On a.Doc='ID' and a.DocID=dm.DocID
	Left Outer Join [sal].[vDevRejectedSto] dn On a.Doc='RD' and a.DocID=dn.DocID
	Left Outer Join [sal].[vDispatchNotesSto] do On a.Doc='RV' and a.DocID=do.DocID
	Left Outer Join [sal].[vInvoicesSto] dp On a.Doc='ID' and a.DocID=dp.DocID
	Group By a.UpdDate,a.Doc,a.DocID,a.StockID,a.WareHID,
		a.ProductID,a.BatchID,b.Name,c.Name,e.Name,e.Detail,f.Batch,f.ExpDate,
		dk.DocLet,do.DocLet,dp.DocLet,dl.DocLet,dm.DocLet,dn.DocLet,
		dk.DocTip,do.DocTip,dp.DocTip,dl.DocTip,dm.DocTip,dn.DocTip,
		dk.DocPto,do.DocPto,dp.DocPto,dl.DocPto,dm.DocPto,dn.DocPto,
		dk.DocNum,do.DocNum,dp.DocNum,dl.DocNum,dm.DocNum,dn.DocNum,
		dk.EntityID,do.EntityID,dp.EntityID,di.EntityID,dj.EntityID,
			dl.EntityID,dm.EntityID,dn.EntityID,
		dk.EntityName,do.EntityName,dp.EntityName,di.EntityName,
			dj.EntityName,dl.EntityName,dm.EntityName,dn.EntityName,
		dk.LogAgentID,do.LogAgentID,dp.LogAgentID,di.LogAgentID,dj.LogAgentID,
			dl.LogAgentID,dm.LogAgentID,dn.LogAgentID,
		dk.LogAgentName,do.LogAgentName,dp.LogAgentName,di.LogAgentName,
			dj.LogAgentName,dl.LogAgentName,dm.LogAgentName,dn.LogAgentName,
		dk.UpdUser,do.UpdUser,dp.UpdUser,di.UpdUser,dj.UpdUser,dl.UpdUser,
		dm.UpdUser,dn.UpdUser,da.UpdUser,db.UpdUser,dc.UpdUser,dd.UpdUser,
		de.UpdUser,df.UpdUser,dg.UpdUser,dh.UpdUser
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockMovProdB]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockMovProdB]
GO
Create Procedure [sto].[uspRepStockMovProdB]
(
	@ProductID int,@BatchID int,@StockID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		--Select STOCKINICIAL
		--Union
		Select UpdDate,Doc,DocID,StockID,WareHID,StockName,WareHName,
			ProductID,BatchID,ProductName,Detail,BatchName,ExpDate,
			Quantity,DocLet,DocTip,DocPto,DocNum,
			EntityID,EntityName,LogAgentID,LogAgentName,UpdUser
			From [sto].[vStockMovProdB]
			Where StockID=@StockID
				and UpdDate>=@DateIni and UpdDate<dateadd(dd,1,@DateEnd)
				and (ProductID=@ProductID or BatchID=@BatchID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS(SELECT 1 from sys.views where name='vDevolutionsSto' and type='v')
	DROP VIEW [pur].[vDevolutionsSto]
GO
Create View [pur].[vDevolutionsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [pur].[Devolutions] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevOrdersSto' and type='v')
	DROP VIEW [pur].[vDevOrdersSto]
GO
Create View [pur].[vDevOrdersSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='',DocTip='',DocPto=0,DocNum=0,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	LogAgentID=0,LogAgentName=''
	From [pur].[DevOrders] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
GO
IF EXISTS(SELECT 1 from sys.views where name='vReceivingsSto' and type='v')
	DROP VIEW [pur].[vReceivingsSto]
GO
Create View [pur].[vReceivingsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='R',DocTip='RC',DocPto=a.RemPto,DocNum=a.RemNum,
	EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [pur].[Receivings] a
	Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
	Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevolutionsSto' and type='v')
	DROP VIEW [sal].[vDevolutionsSto]
GO
Create View [sal].[vDevolutionsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[Devolutions] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevRejectedSto' and type='v')
	DROP VIEW [sal].[vDevRejectedSto]
GO
Create View [sal].[vDevRejectedSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[DevRejected] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDevReceivingsSto' and type='v')
	DROP VIEW [sal].[vDevReceivingsSto]
GO
Create View [sal].[vDevReceivingsSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=d.DevLet,
	DocTip=case when d.DevLet='R' then 'RV' else f.Doc end,
	DocPto=case when d.DevLet='R' then e.DocPto else f.DocPto end,
	DocNum=case when d.DevLet='R' then e.DocNum else f.DocNum end,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[DevReceivings] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
	Left Outer Join [sal].[DevOrders] d On a.OrdID=d.DocID
	Left Outer Join [sal].[DispatchNotes] e On d.DevLet='R' and d.DevID=e.DocID
	Left Outer Join [sal].[Invoices] f On d.DevLet<>'R' and d.DevID=f.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vDispatchNotesSto' and type='v')
	DROP VIEW [sal].[vDispatchNotesSto]
GO
Create View [sal].[vDispatchNotesSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet='R',
	DocTip='RV',DocPto=a.DocPto,DocNum=a.DocNum,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[DispatchNotes] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
GO
IF EXISTS(SELECT 1 from sys.views where name='vInvoicesSto' and type='v')
	DROP VIEW [sal].[vInvoicesSto]
GO
Create View [sal].[vInvoicesSto]
AS
Select a.DocID,a.UpdDate,a.UpdUser,DocLet=a.DocLet,
	DocTip='FV',DocPto=a.DocPto,DocNum=a.DocNum,
	EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
	a.LogAgentID,LogAgentName=isnull(c.Name,'')
	From [sal].[Invoices] a
	Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
	Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
GO
IF EXISTS(SELECT 1 from sys.views where name='vStockSerialsMov' and type='v')
	DROP VIEW [sto].[vStockSerialsMov]
GO
Create View [sto].[vStockSerialsMov]
As
	Select a.UpdDate,a.Doc,a.DocID,a.StockID,a.WareHID,a.SerialID,
		StockName=isnull(b.Name,''),WareHName=isnull(c.Name,''),
		UnitItem=a.Quantity,d.TraceCode,d.LabelCode,d.ProductID,d.BatchID,
		ProductName=isnull(e.Name,''),Detail=isnull(e.Detail,''),
		BatchName=isnull(f.Batch,''),VtoDate=f.VtoDate,
	DocLet=case 
		when a.Doc='IC' then dk.DocLet
		when a.Doc='RV' then do.DocLet
		when a.Doc='FV' then dp.DocLet
		when a.Doc='DV' then dl.DocLet
		when a.Doc='ID' then dm.DocLet
		when a.Doc='RD' then dn.DocLet
		else '' end,
	DocTip=case 
		when a.Doc='IC' then dk.DocTip
		when a.Doc='RV' then do.DocTip
		when a.Doc='FV' then dp.DocTip
		when a.Doc='DV' then dl.DocTip
		when a.Doc='ID' then dm.DocTip
		when a.Doc='RD' then dn.DocTip
		else '' end,
	DocPto=case 
		when a.Doc='IC' then dk.DocPto
		when a.Doc='RV' then do.DocPto
		when a.Doc='FV' then dp.DocPto
		when a.Doc='DV' then dl.DocPto
		when a.Doc='ID' then dm.DocPto
		when a.Doc='RD' then dn.DocPto
		else 0 end,
	DocNum=case 
		when a.Doc='IC' then dk.DocNum
		when a.Doc='RV' then do.DocNum
		when a.Doc='FV' then dp.DocNum
		when a.Doc='DV' then dl.DocNum
		when a.Doc='ID' then dm.DocNum
		when a.Doc='RD' then dn.DocNum
		else 0 end,
	EntityID=case 
		when a.Doc='IC' then dk.EntityID
		when a.Doc='RV' then do.EntityID
		when a.Doc='FV' then dp.EntityID
		when a.Doc='DC' then di.EntityID
		when a.Doc='OD' then dj.EntityID
		when a.Doc='DV' then dl.EntityID
		when a.Doc='ID' then dm.EntityID
		when a.Doc='RD' then dn.EntityID
		else 0 end,
	EntityName=case 
		when a.Doc='IC' then dk.EntityName
		when a.Doc='RV' then do.EntityName
		when a.Doc='FV' then dp.EntityName
		when a.Doc='DC' then di.EntityName
		when a.Doc='OD' then dj.EntityName
		when a.Doc='DV' then dl.EntityName
		when a.Doc='ID' then dm.EntityName
		when a.Doc='RD' then dn.EntityName
		else '' end,
	LogAgentID=case 
		when a.Doc='IC' then dk.LogAgentID
		when a.Doc='RV' then do.LogAgentID
		when a.Doc='FV' then dp.LogAgentID
		when a.Doc='DC' then di.LogAgentID
		when a.Doc='OD' then dj.LogAgentID
		when a.Doc='DV' then dl.LogAgentID
		when a.Doc='ID' then dm.LogAgentID
		when a.Doc='RD' then dn.LogAgentID
		else 0 end,
	LogAgentName=case 
		when a.Doc='IC' then dk.LogAgentName
		when a.Doc='RV' then do.LogAgentName
		when a.Doc='FV' then dp.LogAgentName
		when a.Doc='DC' then di.LogAgentName
		when a.Doc='OD' then dj.LogAgentName
		when a.Doc='DV' then dl.LogAgentName
		when a.Doc='ID' then dm.LogAgentName
		when a.Doc='RD' then dn.LogAgentName
		else '' end,
	UpdUser=case 
		when a.Doc='IC' then dk.UpdUser
		when a.Doc='RV' then do.UpdUser
		when a.Doc='FV' then dp.UpdUser
		when a.Doc='DC' then di.UpdUser
		when a.Doc='OD' then dj.UpdUser
		when a.Doc='DV' then dl.UpdUser
		when a.Doc='ID' then dm.UpdUser
		when a.Doc='RD' then dn.UpdUser
		when a.Doc='AN' then da.UpdUser
		when a.Doc='AP' then db.UpdUser
		when a.Doc='OT' then dc.UpdUser
		when a.Doc='DE' then dd.UpdUser
		when a.Doc='IN' then de.UpdUser
		when a.Doc='PE' then df.UpdUser
		--when a.Doc='OS' then dg.UpdUser
		when a.Doc='TR' then dh.UpdUser
		else '' end
	From [sto].[Movements] a
	Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
	Left Outer Join [sto].[WareHouses] c On a.WareHID=c.WareHID
	Left Outer Join [pro].[ProdSerials] d On a.SerialID=d.SerialID
	Left Outer Join [pro].[Products] e On d.ProductID=e.ProductID
	Left Outer Join [pro].[Batchs] f On d.BatchID=f.BatchID
	Left Outer Join [sto].[AdjustmentsNeg] da On a.Doc='AN' and a.DocID=da.DocID
	Left Outer Join [sto].[AdjustmentsPos] db On a.Doc='AP' and a.DocID=db.DocID
	Left Outer Join [sto].[DesOrders] dc On a.Doc='OT' and a.DocID=dc.DocID
	Left Outer Join [sto].[Destructions] dd On a.Doc='DE' and a.DocID=dd.DocID
	Left Outer Join [sto].[Inventories] de On a.Doc='IN' and a.DocID=de.DocID
	Left Outer Join [sto].[Losses] df On a.Doc='PE' and a.DocID=df.DocID
	--Left Outer Join [sto].[SerOrders] dg On a.Doc='OS' and a.DocID=dg.DocID
	Left Outer Join [sto].[Transfers] dh On a.Doc='TR' and a.DocID=dh.DocID
	Left Outer Join [pur].[vDevolutionsSto] di On a.Doc='DC' and a.DocID=di.DocID
	Left Outer Join [pur].[vDevOrdersSto] dj On a.Doc='OD' and a.DocID=dj.DocID
	Left Outer Join [pur].[vReceivingsSto] dk On a.Doc='IC' and a.DocID=dk.DocID
	Left Outer Join [sal].[vDevolutionsSto] dl On a.Doc='DV' and a.DocID=dl.DocID
	Left Outer Join [sal].[vDevReceivingsSto] dm On a.Doc='ID' and a.DocID=dm.DocID
	Left Outer Join [sal].[vDevRejectedSto] dn On a.Doc='RD' and a.DocID=dn.DocID
	Left Outer Join [sal].[vDispatchNotesSto] do On a.Doc='RV' and a.DocID=do.DocID
	Left Outer Join [sal].[vInvoicesSto] dp On a.Doc='ID' and a.DocID=dp.DocID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockSerialsTra]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockSerialsTra]
GO
Create Procedure [sto].[uspRepStockSerialsTra]
(
	@SerialID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [sto].[vStockSerialsMov]
			Where SerialID=@SerialID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockSerialsPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockSerialsPro]
GO
Create Procedure [sto].[uspRepStockSerialsPro]
(
	@ProductID int,@BatchID int,@StockID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [sto].[vStockSerialsMov]
			Where StockID=@StockID
				and UpdDate>=@DateIni and UpdDate<dateadd(dd,1,@DateEnd)
				and (ProductID=@ProductID or BatchID=@BatchID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockSerialsAct]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockSerialsAct]
GO
Create Procedure [sto].[uspRepStockSerialsAct]
(
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SerialID,a.UnitItem,a.PackID,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			a.BatchID,BatchName=isnull(c.Batch,''),VtoDate=c.VtoDate,
			a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
			From [pro].[ProdSerials] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
			Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
			Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
			Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
			Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
			Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
			Where a.Active=1
				and (@ProductID=0 or @ProductID=a.ProductID)
				and (@BatchID=0 or @BatchID=a.BatchID)
				and (@StockID=0 or @StockID=a.StockID)
				and (@WareHID=0 or @WareHID=a.WareHID)
				and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
				and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
				and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
				and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockUniWgBat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockUniWgBat]
GO
Create Procedure [sto].[uspRepStockUniWgBat]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			BatchName=isnull(c.Batch,''),ExpDate=isnull(c.ExpDate,''),
			Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.ProductID,
			b.Name,b.Detail,c.Batch,c.ExpDate,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockUniWhBat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockUniWhBat]
GO
Create Procedure [sto].[uspRepStockUniWhBat]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			BatchName=isnull(c.Batch,''),ExpDate=isnull(c.ExpDate,''),
			Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,
			b.Name,b.Detail,c.Batch,c.ExpDate,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockUniWgExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockUniWgExp]
GO
Create Procedure [sto].[uspRepStockUniWgExp]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			ExpDate=isnull(c.ExpDate,''),Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.ProductID,
			b.Name,b.Detail,c.ExpDate,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockUniWhExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockUniWhExp]
GO
Create Procedure [sto].[uspRepStockUniWhExp]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			ExpDate=isnull(c.ExpDate,''),Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,
			b.Name,b.Detail,c.ExpDate,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockUniWgPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockUniWgPro]
GO
Create Procedure [sto].[uspRepStockUniWgPro]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.ProductID,
			b.Name,b.Detail,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockUniWhPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockUniWhPro]
GO
Create Procedure [sto].[uspRepStockUniWhPro]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,
			b.Name,b.Detail,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWgBat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWgBat]
GO
Create Procedure [sto].[uspRepStockValWgBat]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			BatchName=isnull(c.Batch,''),ExpDate=isnull(c.ExpDate,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.Batch,c.ExpDate,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWhBat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWhBat]
GO
Create Procedure [sto].[uspRepStockValWhBat]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			BatchName=isnull(c.Batch,''),ExpDate=isnull(c.ExpDate,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.Batch,c.ExpDate,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWgExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWgExp]
GO
Create Procedure [sto].[uspRepStockValWgExp]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			ExpDate=isnull(c.ExpDate,''),Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.ExpDate,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWhExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWhExp]
GO
Create Procedure [sto].[uspRepStockValWhExp]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			ExpDate=isnull(c.ExpDate,''),Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.ExpDate,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWgPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWgPro]
GO
Create Procedure [sto].[uspRepStockValWgPro]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWhPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWhPro]
GO
Create Procedure [sto].[uspRepStockValWhPro]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WareHID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WareHID,WareHName=isnull(e.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Movements] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WareHID=0 or @WareHID=a.WareHID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
		Group By a.StockID,a.WareHID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,d.Name,e.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetSerOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetSerOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsSerOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsSerOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsSerOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsSerOrders]
GO

Create Procedure [sto].[uspGetSerOrders]
As
Begin
	Select docid,docdate,ing,ingid,
		productname,detail,batchname,vtodate,stdid
		From [sto].[vSerOrders]
End	
GO

Create Procedure [sto].[uspGetDocsSerOrders] 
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
		Set @Souser='[sto].[vDopSerOrders]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosSerOrders]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocSerOrders]'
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

Create Procedure [sto].[uspActDocsSerOrders] 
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
		Update [sto].[SerOrders] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[SerOrders]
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
