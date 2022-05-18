Create Or Alter Procedure [sto].[uspGetSerReceivings] 
(
	@StockID int,@ProductID int,
	@Batch varchar(20),@ExpDate char(4),
	@Ing char(2),@IngID int,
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
			b.ProductID,b.BatchID,QtyRem=b.QtyRem,QtyIng=b.QtyIng+b.QtyRet
			From [pur].[Receivings] a
			Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
			Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
			Where a.StdID<>'A' and b.Controlled=0
				and a.StockID=@StockID and b.ProductID=@ProductID
				and c.Batch=@Batch and c.ExpDate=@ExpDate
				and (@IngID=0 or (@Ing='IC' and a.DocID=@IngID))
		Union
		Select a.CreDate,a.DocTyp,a.DocID,
			Doc=a.DocTyp,DocLet='X',DocPto=0,DocNum=a.DocID,
			b.ProductID,b.BatchID,QtyRem=b.QtyInv,QtyIng=b.QtyIng+b.QtyRet
			From [sto].[Inventories] a
			Left Outer Join [sto].[InventoriesDetail] b On a.DocID=b.DocID
			Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
			Where a.StdID<>'A' and b.Controlled=0
				and a.StockID=@StockID and b.ProductID=@ProductID
				and c.Batch=@Batch and c.ExpDate=@ExpDate
				and (@IngID=0 or (@Ing='IN' and a.DocID=@IngID))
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

Create Or Alter Procedure [sto].[uspAddProdReceivings] 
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
			Declare @IngID int=0,@ProductID int,
				@Batch varchar(20),@ExpDate char(4)
			Select @IngID=y.DocID,@ProductID=ProductID,
				@Batch=Batch,@ExpDate=ExpDate
				From OpenXml (@iDoc,@XmlPath,2) 
					With (IngID int,ProductID int,
						Batch varchar(20),ExpDate char(4)) x
				Left Outer Join [pur].[Receivings] y On y.DocID=x.IngID
					and y.StdID<>'A'
				Where y.DocID is not null
			If @IngID>0
				Begin
					Insert Into [pro].[Batchs]
						(ProductID,Batch,Active,VtoDate,
							Gtin,BarCode,Troquel,CreUser)
						Select x.ProductID,x.Batch,Active=1,x.VtoDate,
							y.Gtin,y.BarCode,y.Troquel,@UserLog
							From OpenXml (@iDoc,@XmlPath,2) 
							With (ProductID int,BatchID int,
								Batch varchar(20),VtoDate datetime,ExpDate char(4)) x
							Left Outer Join [pro].[Products] y On x.ProductID=y.ProductID
							Left Outer Join [pro].[Batchs] z On x.ProductID=y.ProductID
								and x.Batch=z.Batch and x.ExpDate=z.ExpDate
								and z.Active=1
							Where x.BatchID=0 and z.BatchID is null
					Insert Into [pur].[ReceivingsDetail]
						(DocID,WarehID,Item,ProductID,BatchID,QtyRem,
							SNTInf,Serialized,Labelled)
						Select x.IngID,x.WarehID,Item=0,x.ProductID,z.BatchID,
							QtyRem=0,x.SNTInf,x.Serialized,x.Labelled
							From OpenXml (@iDoc,@XmlPath,2) 
							With (IngID int,WarehID int,ProductID int,BatchID int,
									SNTInf bit,Serialized bit,Labelled bit,
									Batch varchar(20),ExpDate char(4)) x
							Left Outer Join [pro].[Batchs] z On x.ProductID=z.ProductID
								and x.Batch=z.Batch and x.ExpDate=z.ExpDate
								and z.Active=1
				End
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Select a.CreDate,a.DocTyp,a.DocID,
				Doc=case when a.RemNum>0 then 'RC' else 'FC' end,
				DocLet=case when a.RemNum>0 then a.RemLet else a.InvLet end,
				DocPto=case when a.RemNum>0 then a.RemPto else a.InvPto end,
				DocNum=case when a.RemNum>0 then a.RemNum else a.InvNum end,
				b.ProductID,b.BatchID,QtyRem=b.QtyRem,QtyIng=b.QtyIng+b.QtyRet
				From [pur].[Receivings] a
				Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
				Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
				Where a.DocID=@IngID
					and b.ProductID=@ProductID
					and c.Batch=@Batch and c.ExpDate=@ExpDate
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

Create Or Alter Procedure [sto].[uspAddProdInventories] 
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
			Declare @IngID int=0,@ProductID int,
				@Batch varchar(20),@ExpDate char(4)
			Select @IngID=y.DocID,@ProductID=ProductID,
				@Batch=Batch,@ExpDate=ExpDate
				From OpenXml (@iDoc,@XmlPath,2) 
					With (IngID int,ProductID int,
						Batch varchar(20),ExpDate char(4)) x
				Left Outer Join [sto].[Inventories] y On y.DocID=x.IngID
					and y.StdID<>'A'
				Where y.DocID is not null
			If @IngID>0
				Begin
					Insert Into [pro].[Batchs]
						(ProductID,Batch,Active,VtoDate,
							Gtin,BarCode,Troquel,CreUser)
						Select x.ProductID,x.Batch,Active=1,x.VtoDate,
							y.Gtin,y.BarCode,y.Troquel,@UserLog
							From OpenXml (@iDoc,@XmlPath,2) 
							With (ProductID int,BatchID int,
								Batch varchar(20),VtoDate datetime,ExpDate char(4)) x
							Left Outer Join [pro].[Products] y On x.ProductID=y.ProductID
							Left Outer Join [pro].[Batchs] z On x.ProductID=y.ProductID
								and x.Batch=z.Batch and x.ExpDate=z.ExpDate
								and z.Active=1
							Where x.BatchID=0 and z.BatchID is null
					Insert Into [sto].[InventoriesDetail]
						(DocID,WarehID,Item,ProductID,BatchID,QtyInv,
							SNTInf,Serialized,Labelled)
						Select x.IngID,x.WarehID,Item=0,x.ProductID,z.BatchID,
							QtyRem=0,x.SNTInf,x.Serialized,x.Labelled
							From OpenXml (@iDoc,@XmlPath,2) 
							With (IngID int,WarehID int,ProductID int,BatchID int,
									SNTInf bit,Serialized bit,Labelled bit,
									Batch varchar(20),ExpDate char(4)) x
							Left Outer Join [pro].[Batchs] z On x.ProductID=z.ProductID
								and x.Batch=z.Batch and x.ExpDate=z.ExpDate
								and z.Active=1
				End
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Select a.CreDate,a.DocTyp,a.DocID,
				Doc=a.DocTyp,DocLet='X',DocPto=0,DocNum=a.DocID,
				b.ProductID,b.BatchID,QtyRem=b.QtyInv,QtyIng=b.QtyIng+b.QtyRet
				From [sto].[Inventories] a
				Left Outer Join [sto].[InventoriesDetail] b On a.DocID=b.DocID
				Left Outer Join [pro].[Batchs] c On b.BatchID=c.BatchID
				Where a.DocID=@IngID
					and b.ProductID=@ProductID
					and c.Batch=@Batch and c.ExpDate=@ExpDate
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

Create Or Alter Procedure [sto].[uspDelProdReceivings] 
(
	@DocID int,@ProductID int,@BatchID int,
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
			Delete [pur].[ReceivingsDetail]
				Where DocID=@DocID and ProductID=@ProductID and BatchID=@BatchID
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

Create Or Alter Procedure [sto].[uspDelProdInventories] 
(
	@DocID int,@ProductID int,@BatchID int,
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
			Delete [sto].[InventoriesDetail]
				Where DocID=@DocID and ProductID=@ProductID and BatchID=@BatchID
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
			Declare @WRetIngID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetIng') -- INGRESOS RETENIDOS
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @StockID int,@WarehID int,@ProductID int,
				@BatchID int,@UnitItem int,@UnitPack int,
				@SNTInf bit,@Labelled bit,@SerieLength int,
				@SetPack bit,@VtoDate date,@Gtin char(14),
				@Note varchar(250),@Incidence bit
			Select @StockID=StockID,@WarehID=WarehID,
				@ProductID=ProductID,@BatchID=BatchID,
				@VtoDate=VtoDate,@Gtin=Gtin,
				@Note=Note,@Incidence=Incidence,
				@UnitItem=UnitItem,@UnitPack=UnitPack,
				@SNTInf=SNTInf,@Labelled=Labelled,
				@SerieLength=len(Serie),@SetPack=SetPack
				From OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int,WarehID int,ProductID int,
					BatchID int,UnitItem int,UnitPack int,
					SNTInf bit,Labelled bit,Serie varchar(20),
					SetPack bit,VtoDate date,Gtin char(14),
					Note varchar(250),Incidence bit)

			Update [pro].[Batchs] Set VtoDate=@VtoDate
				Where BatchID=@BatchID and VtoDate<>@VtoDate

			Update [pro].[Products] Set Gtin=@Gtin
				Where ProductID=@ProductID and Gtin<>@Gtin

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
				(ProductID,BatchID,StockID,Active,WarehID,
					SerieLength,Labelled,SNTInf,UnitItem,
					LabelCode,TraceCode,Doc,IngID,PackID,CreUser)
				Select @ProductID,@BatchID,@StockID,Active=1,
					case when Retained=1 then @WRetIngID else @WarehID end,
					@SerieLength,@Labelled,@SNTInf,@UnitItem,
					LabelCode,TraceCode,DocTyp,DocID,@PackID,@UserLog
					From OpenXml (@iDoc,@XmlPathSeries,2) 
					With (LabelCode varchar(100),TraceCode varchar(38),
						DocTyp char(2),DocID int,Retained bit)

			Update [sto].[IncomesControl] 
				Set Incidence=@Incidence,Note=@Note
				From [sto].[IncomesControl]
				Where DocID=(Select Top 1 z.DocID
					From OpenXml (@iDoc,@XmlPathSeries,2)
						With (TraceCode varchar(38)) x
					Left Outer Join [pro].[ProdSerials] y On x.TraceCode=y.TraceCode
					Left Outer Join [sto].[IncomesControl] z On y.Doc=z.Ing and y.IngID=z.IngID
						and y.ProductID=z.ProductID and y.BatchID=z.BatchID
						and y.CreUser=z.CreUser and y.CreDate=z.CreDate)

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
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathReceivings varchar(100),@UserLog varchar(20)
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
			Declare @StockID int,@WarehID int,@Note varchar(250),
				@DocDate datetime=getdate(),@Serialized bit
			Select @StockID=StockID,@WarehID=WarehID,
				@Serialized=Serialized,@Note=Note
				From OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int,WarehID int,Serialized bit,Note varchar(250))
			Insert Into [sto].[IncomesControl]
				(StockID,WarehID,Note,DocDate,ProductID,BatchID,Ing,IngID,
					QtyIng,QtyRet,CreUser,Incidence,Serialized)
				Select @StockID,@WarehID,@Note,@DocDate,x.ProductID,x.BatchID,x.DocTyp,x.DocID,
					x.QtyApt,x.QtyRet,@UserLog,
					Incidence=case when x.QtyRet>0 then 1 else 0 end,@Serialized
					From OpenXml (@iDoc,@XmlPathReceivings,2) 
					With (DocTyp char(2),DocID int,ProductID int,BatchID int,
						QtyApt int,QtyRet int) x
					Where x.QtyApt>0 or x.QtyRet>0
			Update [pur].[ReceivingsDetail]
				Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet,
					Controlled=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then 1 else 0 end,
					ConUser=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then @UserLog else '' end,
					ConDate=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then getdate() else null end
				From [pur].[ReceivingsDetail] y,
				(Select DocID=x.DocID,ProductID=x.ProductID,BatchID=x.BatchID,
					QtyIng=x.QtyApt,QtyRet=x.QtyRet
					From OpenXml (@iDoc,@XmlPathReceivings,2) 
					With (DocID int,ProductID int,BatchID int,
						QtyApt int,QtyRet int) x
						Where x.QtyApt>0 or x.QtyRet>0) z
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
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathReceivings varchar(100),@UserLog varchar(20)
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
			Declare @StockID int,@WarehID int,@Note varchar(250),
				@DocDate datetime=getdate(),@Serialized bit
			Select @StockID=StockID,@WarehID=WarehID,
				@Serialized=Serialized,@Note=Note
				From OpenXml (@iDoc,@XmlPath,2) 
				With (StockID int,WarehID int,Serialized bit,Note varchar(250))
			Insert Into [sto].[IncomesControl]
				(StockID,WarehID,Note,DocDate,ProductID,BatchID,Ing,IngID,
					QtyIng,QtyRet,CreUser,Incidence,Serialized)
				Select @StockID,@WarehID,@Note,@DocDate,x.ProductID,x.BatchID,x.DocTyp,x.DocID,
					x.QtyApt,x.QtyRet,@UserLog,
					Incidence=case when x.QtyRet>0 then 1 else 0 end,@Serialized
					From OpenXml (@iDoc,@XmlPathReceivings,2) 
					With (DocTyp char(2),DocID int,ProductID int,BatchID int,
						QtyApt int,QtyRet int) x
					Where x.QtyApt>0 or x.QtyRet>0
			Update [sto].[InventoriesDetail]
				Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet,
					Controlled=case when QtyInv=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then 1 else 0 end,
					ConUser=case when QtyInv=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then @UserLog else '' end,
					ConDate=case when QtyInv=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then getdate() else null end
				From [sto].[InventoriesDetail] y,
				(Select DocID=x.DocID,ProductID=x.ProductID,BatchID=x.BatchID,
					QtyIng=x.QtyApt,QtyRet=x.QtyRet
					From OpenXml (@iDoc,@XmlPathReceivings,2) 
					With (DocID int,ProductID int,BatchID int,
						QtyApt int,QtyRet int) x
						Where x.QtyApt>0 or x.QtyRet>0) z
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
