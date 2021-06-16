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
			Update [pro].[ProdSerials]
				Set PackID=@PackID
				Where SerialID In (Select SerialID
				From OpenXml (@iDoc,@XmlPathSeries,2) 
					With (SerialID int))
			Select a.SerialID,a.PackID,
				LabelPack=isnull(b.LabelCode,''),
				StockName=isnull(c.Name,''),WarehName=isnull(d.Name,'')
				From [pro].[ProdSerials] a
					Left Outer Join [pro].[ProdPacks] b On a.PackID=b.PackID
					Left Outer Join [sto].[Stocks] c On b.StockID=c.StockID
					Left Outer Join [sto].[WareHouses] d On b.WarehID=d.WarehID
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

