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
		Select a.DocID,a.DocDate,a.StdID,a.LaboratoryID,
			a.LListID,a.ListNum,a.LListNote,a.Formula,a.Note,
			a.LaboratoryName,a.LListName,
			a.PerVarPrice,a.DayVarPrice,
			Disc1=case when a.StdID='' then b.Disc1 else a.Disc1 end,
			Disc2=case when a.StdID='' then b.Disc2 else a.Disc2 end,
			Disc3=case when a.StdID='' then b.Disc3 else a.Disc3 end,
			a.PricePubCI,a.PricePubSI,a.PriceDroCI,a.PriceDroSI,
			a.PricePurCI,a.PricePurSI,a.PriceUnlCi,a.PriceUnlSI,
			a.PriceUniCI,a.PriceUniSi,
			a.LDisc1,a.LDisc2,a.LDisc3
			From [pur].[vLabPriceListValues] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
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

Create or Alter Procedure [pur].[uspGetPricesProdCtrl] 
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*
			From [pur].[vLabPricesListProducts] a
			Where a.DocID=@DocID
				and a.LPriceBase>0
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
Create Or Alter Procedure [pur].[uspUpdPricesListCtrl]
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
