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
			Doc=case when a.RemNum>0 then 'RC' else 'FC' end,
			DocLet=case when a.RemNum>0 then a.RemLet else a.InvLet end,
			DocPto=case when a.RemNum>0 then a.RemPto else a.InvPto end,
			DocNum=case when a.RemNum>0 then a.RemNum else a.InvNum end,
			b.ProductID,b.BatchID,b.QtySer,
			QtyRec=case when b.QtyIng>b.QtyRem then b.QtyIng else b.QtyRem end
			From [pur].[Receivings] a
			Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
			Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
			Where a.StdID<>'A' and b.Retained=0 and b.Controlled=0
				and a.StockID=@StockID and b.ProductID=@ProductID
				and c.Batch=@Batch and c.ExpDate=@ExpDate
				and case when b.QtyIng>b.QtyRem then b.QtyIng else b.QtyRem end>b.QtySer
		Union
		Select a.CreDate,a.DocTyp,a.DocID,
			Doc=a.DocTyp,DocLet='X',DocPto=0,DocNum=a.DocID,
			b.ProductID,b.BatchID,QtyRec=b.QtyInv,b.QtySer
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

Create Or Alter Procedure [sto].[uspUpdProdSerials] 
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
				@SntInf bit,@Labelled bit,@SerieLength int,
				@SetPack bit,@VtoDate date
			Select @StockID=StockID,@WarehID=WarehID,
				@ProductID=ProductID,@BatchID=BatchID,
				@VtoDate=VtoDate,
				@UnitItem=UnitItem,@UnitPack=UnitPack,
				@SntInf=SntInf,@Labelled=Labelled,
				@SerieLength=len(Serie),@SetPack=SetPack
				From OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int,WarehID int,ProductID int,
					BatchID int,UnitItem int,UnitPack int,
					SntInf bit,Labelled bit,Serie varchar(20),
					SetPack bit,VtoDate date)

			Update [pro].[Batchs] Set VtoDate=@VtoDate
				Where BatchID=@BatchID and VtoDate<>@VtoDate

			Declare @PackID int=0
			If @SetPack=1
				Begin
					Insert Into [pro].[ProdPacks]
						(ProductID,BatchID,Active,Cancel,
							StockID,WarehID,UnitPack,CreUser) 
						Values (@ProductID,@BatchID,1,0,
						@StockID,@WarehID,@UnitPack,@UserLog)
					Set @PackID=(Select Scope_Identity())
				End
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

Create Or Alter Procedure [sto].[uspUpdProdReceivings] 
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[ReceivingsDetail]
				Set QtyIng=z.QtyIng,Controlled=1,
					ConUser=@UserLog,ConDate=getdate()
				From [pur].[ReceivingsDetail] y,
				(Select DocID=x.DocID,ProductID=x.ProductID,
					BatchID=x.BatchID,QtyIng=x.QtyIng
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,ProductID int,
						BatchID int,QtyIng int) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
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

Create Or Alter Procedure [sto].[uspUpdProdInventories] 
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sto].[InventoriesDetail]
				Set QtyInv=z.QtyIng,Controlled=1,
					ConUser=@UserLog,ConDate=getdate()
				From [sto].[InventoriesDetail] y,
				(Select DocID=x.DocID,ProductID=x.ProductID,
					BatchID=x.BatchID,QtyIng=x.QtyIng
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,ProductID int,
						BatchID int,QtyIng int) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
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
