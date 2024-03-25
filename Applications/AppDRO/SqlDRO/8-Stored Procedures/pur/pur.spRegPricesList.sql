Create Or Alter Procedure [pur].[uspGetPricesListCtrl] 
(
	@DocID int,@LaboratoryID int,
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DocDate,a.StdID,a.LaboratoryID,a.LListID,a.ListNum,
			LaboratoryName=ISNULL(b.Name,''),LListName=ISNULL(c.Name,'')
			From [pur].[LabPricesList] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [pur].[LabPriceList] c On a.LListID=c.LListID
			Where (a.DocID=@DocID or @DocID=0)
				and (a.LaboratoryID=@LaboratoryID or @LaboratoryID=0)
				and a.StdID=@StdID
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


Create Or Alter Procedure [pur].[uspGetPricesListProd]
(
	@DocID int, @UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,Units=isnull(b.Units,0),
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.LabProdID,a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,
			a.Troquel,a.Gtin,a.Certificate,a.LabProduct,a.LabDetail,
			a.PriceDroSI,a.PriceDroCI,a.PricePubSI,a.PricePubCI,
			a.PricePurSI,a.PricePurCI,a.PriceUniSI,a.PriceUniCI,
			a.PriceUnlSI,a.PriceUnlCI,a.UnitPack,
			a.Iva,a.ImpInt,a.Note,a.DatAdic,a.DatVar1,a.DatVar2,
			a.Discontinued,a.TempLack,a.IvaExento,
			a.PPriceLis,a.PDisc1,a.PDisc2,a.PDisc3,a.PDisc4,
			a.PQtyIng,a.PQtyPay,a.PPriceFix,
			a.LPriceLis,a.LDisc1,a.LDisc2,a.LDisc3,a.LDisc4,
			a.LQtyIng,a.LQtyPay,a.LPriceFix,a.UpdPrice
			From [pur].[LabPricesListProducts] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Where a.DocID=@DocID and a.ProductID>0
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

--FALTA VER QUE VOY A GRABAR
Create Or Alter Procedure [pur].[uspUpdPricesListProd]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathProducts varchar(100),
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
			Update [pro].[Products]
				Set ReplCost=z.ReplCost,PAdjCost=z.PAdjCost,
					Discontinued=z.Discontinued,TempLack=z.TempLack,
					AllowChg=z.AllowChg,AllowDev=z.AllowDev,
					QuoteReq=z.QuoteReq,ClipperCost=z.ClipperCost,
					StockMin=z.StockMin,StockCri=z.StockCri,
					InfNote=z.InfNote,InfDays=z.InfDays,
					InfUser=@UserLog,InfDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,ReplCost=x.ReplCost,
					PAdjCost=x.PAdjCost,Discontinued=x.Discontinued,
					TempLack=x.TempLack,AllowChg=x.AllowChg,AllowDev=x.AllowDev,
					QuoteReq=x.QuoteReq,ClipperCost=x.ClipperCost,
					StockMin=x.StockMin,StockCri=x.StockCri,
					InfDays=x.InfDays,InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,
						Discount1 smallmoney,Discount2 smallmoney,
						Active bit,Enabled bit,
						ReplCost money,UPrice money,
						PAdjCost decimal(19,7),Discontinued bit,
						TempLack bit,AllowChg bit,AllowDev bit,
						QuoteReq bit,ClipperCost bit,
						StockMin int,StockCri int,
						InfDays int,InfNote varchar(250)) x) z
				Where y.ProductID=z.ProductID and
					(y.ReplCost<>z.ReplCost 
						or y.PAdjCost<>z.PAdjCost 
						or y.Discontinued<>z.Discontinued
						or y.TempLack<>z.TempLack
						or y.AllowChg<>z.AllowChg
						or y.StockMin<>z.StockMin
						or y.StockCri<>z.StockCri
						or y.InfDays<>z.InfDays
						or y.InfNote<>z.InfNote)
			Exec sp_xml_removedocument @iDoc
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
