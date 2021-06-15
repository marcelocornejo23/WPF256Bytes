Create Or Alter Procedure [sto].[uspGetSerReceivings] 
(
	@StockID int,@ProductID int,
	@Batch varchar(20),@ExpDate char(4),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CreDate,a.DocTyp,a.DocID,
			Doc=case when a.RemNum>0 then 'RV' else 'FC' end,
			DocLet=case when a.RemNum>0 then a.RemLet else a.InvLet end,
			DocPto=case when a.RemNum>0 then a.RemPto else a.InvPto end,
			DocNum=case when a.RemNum>0 then a.RemNum else a.InvNum end,
			b.BatchID,QtyRec=b.QtyIng,b.QtySer
			From [pur].[Receivings] a
			Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
			Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
			Where a.StdID<>'A' and b.Retained=0
				and a.StockID=@StockID and b.ProductID=@ProductID
				and c.Batch=@Batch and c.ExpDate=@ExpDate
				and b.QtyIng>b.QtySer
		Union
		Select a.CreDate,a.DocTyp,a.DocID,
			Doc=a.DocTyp,DocLet='X',DocPto=0,DocNum=a.DocID,
			b.BatchID,QtyRec=b.QtyInv,b.QtySer
			From [sto].[Inventories] a
			Left Outer Join [sto].[InventoriesDetail] b On a.DocID=b.DocID
			Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
			Where a.StdID<>'A' and b.Retained=0
				and a.StockID=@StockID and b.ProductID=@ProductID
				and c.Batch=@Batch and c.ExpDate=@ExpDate
				and b.QtyInv>b.QtySer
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

Create Or Alter Procedure [sto].[uspGetSerActSerials] 
(
	@ProductID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select TraceCode
			From [pro].[ProdSerials]
			Where ProductID=@ProductID and Active=1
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

Create Or Alter Procedure [sto].[uspUpdSerProducts] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSeries varchar(100),@UserLog varchar(20)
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
			Declare @StockID int,@WarehID int,@ProductID int,
				@BatchID int,@UnitItem int,@UnitPack int,
				@SntInf bit,@Labelled bit,@SerieLength int
			Select @StockID=StockID,@WarehID=WarehID,
				@ProductID=ProductID,@BatchID=BatchID,
				@UnitItem=UnitItem,@UnitPack=UnitPack,
				@SntInf=SntInf,@Labelled=Labelled,
				@SerieLength=len(Serie)
				From OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int,WarehID int,ProductID int,
					BatchID int,UnitItem int,UnitPack int,
					SntInf bit,Labelled bit,Serie varchar(20))
			Declare @PackID int=0
			Insert Into [pro].[ProdSerials]
				(ProductID,BatchID,StockID,WarehID,Active,
					SerieLength,Labelled,SNTInf,UnitItem,
					LabelCode,TraceCode,Doc,IngID,PackID,CreUser)
				Select @ProductID,@BatchID,@StockID,@WarehID,1,
					@SerieLength,@Labelled,@SntInf,@UnitItem,
					LabelCode,TraceCode,DocTyp,DocID,@PackID,@UserLog
					From OpenXml (@iDoc,@XmlPathSeries,2) 
					With (LabelCode varchar(100),TraceCode varchar(38),
						DocTyp char(2),DocID int)
			Select a.TraceCode,b.SerialID,b.PackID,
				LabelPack=isnull(c.LabelCode,''),
				StockName=isnull(d.Name,''),WarehName=isnull(e.Name,'')
				From OpenXml (@iDoc,@XmlPathSeries,2) 
					With (TraceCode varchar(38)) a
					Left Outer Join [pro].[ProdSerials] b On a.TraceCode=b.TraceCode
					Left Outer Join [pro].[ProdPacks] c On b.PackID=c.PackID
					Left Outer Join [sto].[Stocks] d On c.StockID=d.StockID
					Left Outer Join [sto].[WareHouses] e On c.WarehID=e.WarehID
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsSerOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsSerOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsSerOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsSerOrders]
GO

Create Or Alter Procedure [sto].[uspGetDocsSerOrders] 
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

Create Or Alter Procedure [sto].[uspActDocsSerOrders] 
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
		Update [sto].[SerOrders] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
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
