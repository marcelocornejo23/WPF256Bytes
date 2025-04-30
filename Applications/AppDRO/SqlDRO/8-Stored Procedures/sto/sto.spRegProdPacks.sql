Create or Alter Procedure [sto].[uspGetProdPackSeries]
(
	@StockID int,@ProductID int,@BatchID int,@IngID int,
	@UserLog varchar(20)
)
As
--EXEC [sto].[uspGetProdPackSeries] 1,13530,34987,38420,'MC'
--EXEC [sto].[uspGetProdPackSeries] 1,13530,34987,0,'MC'
Begin
	Begin Try
		Select PackID=0,LabelPack='',a.Active,
			a.StockID,StockName=IsNull(d.Name,''),
			a.WarehID,WarehName=IsNull(e.Name,''),
			a.ProductID,ProductName=IsNull(b.Name,''),Detail=IsNull(b.Detail,''),
			a.BatchID,Batch=IsNull(c.Batch,''),VtoDate=IsNull(c.VtoDate,''),
			BarCode=IsNull(c.BarCode,''),Troquel=IsNull(c.Troquel,''),
			Gtin=IsNull(c.Gtin,''),a.SNTInf,Serialized=1,a.Labelled,
			SerialPackID=a.PackID,
			a.SerialID,a.TraceCode,a.LabelCode,a.SerieLength,
			b.Units,a.UnitItem,QtyDisp=a.UnitItem
			From [pro].[ProdSerials] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
			Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
			Where a.StockID=@StockID and a.ProductID=@ProductID 
				and a.BatchID=@BatchID
				and a.PackID=0 and a.Active=1
				and (@IngID=0 or a.IngID=@IngID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sto].[uspUpdProdPacks] 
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
				@BatchID int,@UnitPack int
			Select @StockID=StockID,@WarehID=WarehID,
				@ProductID=ProductID,@BatchID=BatchID,
				@UnitPack=UnitPack
				From OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int,WarehID int,ProductID int,
					BatchID int,UnitPack int)
			Declare @PackID int=0
			Insert Into [pro].[ProdPacks]
				(ProductID,BatchID,Active,Cancel,
					StockID,WarehID,UnitPack,CreUser) 
				Values (@ProductID,@BatchID,1,0,
				@StockID,@WarehID,@UnitPack,@UserLog)
			Set @PackID=(Select Scope_Identity())
			Insert Into [pro].[ProdPackSerials]
				(PackID,SerialID)
				Select @PackID,SerialID
				From OpenXml (@iDoc,@XmlPathSeries,2) 
					With (SerialID int)
			Select a.SerialID,a.PackID,LabelPack=isnull(b.LabelCode,'')
				From [pro].[ProdSerials] a
					Left Outer Join [pro].[ProdPacks] b On a.PackID=b.PackID
					Where a.PackID=@PackID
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

