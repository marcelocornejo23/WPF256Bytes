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
				and (a.StdID=@StdID or @StdID='')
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
				and (a.LPriceBase>0 or a.LDisc1>0)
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

Create or Alter Procedure [pur].[uspUpdPricesListCtrl]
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
			Declare @DocID int,@PrecioPub bit
			Select @DocID=DocID,@PrecioPub=PrecioPub
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,PrecioPub bit)
			Update [pur].[LabPricesList]
				Set StdID='X'
				Where DocID=@DocID
			Update [pro].[Products]
				Set UPriceUpdID=3,
					PPrice=z.LPriceBase,PPriceDate=z.DocDate
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,LPriceBase=x.LPriceBase,
					DocDate=x.DocDate,
					UpdPPrice=x.UpdPPrice,UpdData=x.UpdData
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,LPriceBase money,
						UpdPPrice bit,UpdData bit,
						DocDate date) x) z
				Where y.ProductID=z.ProductID 
					and z.UpdPPrice=1 and z.UpdData=1
			Update [pro].[Products]
				Set BaseCost=case when y.UpdBaseCost=1 then z.LReplCost else y.BaseCost end,
					UPrice=case when y.UpdUPrice=0 then 
						(case when y.UpdBaseCost=1 then z.LReplCost else y.BaseCost end)+
							round((case when y.UpdBaseCost=1 then z.LReplCost else y.BaseCost end)*y.PAdjPrec/100,2)
						else y.UPrice end,
					UPriceDate=case when y.UpdUPrice=0 then z.DocDate else y.UPriceDate end,
					ReplCostUpdID=3,PDisc1=z.LDisc1,
					PDisc2=z.LDisc2,PDisc3=z.LDisc3,
					ReplCostUser=@UserLog,ReplCostDate=z.DocDate,
					LPrice=z.LPriceBase,LPriceDate=z.DocDate,
					CostCtrlUser=@UserLog,CostCtrlDate=getdate(),
					PAdjPrec=case when y.UpdUPrice=0 then y.PAdjPrec else z.PAdjPrec end,
					UpdReplCost=1,UCostCli=1,
					UpdLPrice=case when @PrecioPub=0 then 0 else UpdLPrice end
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,LPriceBase=x.LPriceBase,
					LReplCost=x.LReplCost,LDisc1=x.LDisc1,
					LDisc2=x.LDisc2,LDisc3=x.LDisc3,
					DocDate=x.DocDate,PAdjPrec=x.PAdjPrec,
					UpdReplCost=x.UpdReplCost,UpdData=x.UpdData
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,LPriceBase money,
						LReplCost money,LDisc1 smallmoney,
						LDisc2 smallmoney,LDisc3 smallmoney,
						UpdReplCost bit,UpdData bit,
						DocDate date,PAdjPrec decimal(19,7)) x) z
				Where y.ProductID=z.ProductID 
					and z.UpdReplCost=1 and z.UpdData=1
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

