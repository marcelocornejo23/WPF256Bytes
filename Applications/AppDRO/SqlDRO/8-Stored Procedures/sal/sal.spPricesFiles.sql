Create Or Alter Procedure [sal].[uspGetPricesListProdFiles]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListID=e.Codigo,a.ProductID,ProductName=b.Name,b.Detail,
			Units=case when b.Units=0 then 1 else b.Units end,
			UnitPrice=b.UPrice,b.BaseCost,b.PAdjPrec,a.Disc1,a.Disc2,
			ProdClipID=isnull(c.ProdCliID,a.ProductID),
			ProdClipName=isnull(c.Description,d.NOM),
			Relacionado=case when a.ProductID>80000 and c.ProdCliID is null then 0 else 1 end
			From [sal].[PricesListProducts] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[ProductsErpHos] c On a.ProductID=c.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] d On isnull(c.ProdCliID,a.ProductID)=d.COD
			Left Outer Join [sal].[PricesList] e On a.PlistID=e.PListID
			Where a.PListID>0 and e.Codigo>0
				and case when a.ProductID>80000 and c.ProdCliID is null then 0 else 1 end=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetPricesListCustFiles]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListID=b.Codigo,a.CustomerID,CustomerName=a.Name,
			DtoTro=isnull(b.DesctoTro,0),DtoHos=isnull(b.DesctoHos,0)
			From [sal].[vCustomersBase] a
			Left Outer Join [sal].[PricesList] b On a.PlistID=b.PListID
			Where a.PListID>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [sal].[uspGetProductsDataFiles]
(
	@UserLog varchar(20)
)
As
--EXEC [sal].[uspGetProductsDataFiles] 'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,ProductName=a.Name,a.Detail,
			a.Active,a.UCostCli,a.UpdReplCosN,a.ReplCostDate,a.CostCtrlDate,
			Units=case when a.Units=0 then 1 else a.Units end,
			a.HTypeID,a.UpdUPrice,a.UpdLPrice,a.UpdBaseCost,
			a.BaseCost,a.BaseCostDate,a.PAdjPrec,
			a.LPrice,a.LPriceDate,
			a.PDisc1,a.PDisc2,a.PDisc3,a.PDiscDate,
			ProdClipID=isnull(b.ProdCliID,a.ProductID),
			ProdClipName=isnull(b.Description,c.NOM),
			Relacionado=case when a.ProductID>80000 and b.ProdCliID is null then 0 else 1 end,
			CostCtrlDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
				when a.HTypeID=1 and l.DaysUpdCostTroq>0 then l.DaysUpdCostTroq
				when a.HTypeID<>1 and l.DaysUpdCostHosp>0 then l.DaysUpdCostHosp
				when a.HTypeID=1 then p.DaysUpdCostTroq
				when a.HTypeID<>1 then p.DaysUpdCostHosp end
			From [pro].[Products] a
			Left Outer Join [pro].[ProductsErpHos] b On a.ProductID=b.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] c On isnull(b.ProdCliID,case when a.ProductID<70000 then a.ProductID else 0 end)=c.COD
			Left Outer Join [pro].[Products] d On b.ProductID=d.ProductID
			Left Outer Join [alf].[Laboratories] l On a.LaboratoryID=l.LaboratoryID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where ((a.Active=1 and 
				case when a.ProductID>70000 and b.ProdCliID is null then 0 else 1 end=1
				and d.Active=1) or isnull(c.ERPCOS,'')<>'')
				and a.ProductID<>80215
			Union
		Select a.ProductID,ProductName=a.Name,a.Detail,
			a.Active,a.UCostCli,a.UpdReplCosN,a.ReplCostDate,a.CostCtrlDate,
			Units=case when a.Units=0 then 1 else a.Units end,
			a.HTypeID,a.UpdUPrice,a.UpdLPrice,a.UpdBaseCost,
			a.BaseCost,a.BaseCostDate,a.PAdjPrec,
			a.LPrice,a.LPriceDate,
			a.PDisc1,a.PDisc2,a.PDisc3,a.PDiscDate,
			ProdClipID=isnull(b.ProdCliID,a.ProductID),
			ProdClipName=isnull(b.Description,c.NOM),
			Relacionado=case when a.ProductID>80000 and b.ProdCliID is null then 0 else 1 end,
			CostCtrlDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
				when a.HTypeID=1 and l.DaysUpdCostTroq>0 then l.DaysUpdCostTroq
				when a.HTypeID<>1 and l.DaysUpdCostHosp>0 then l.DaysUpdCostHosp
				when a.HTypeID=1 then p.DaysUpdCostTroq
				when a.HTypeID<>1 then p.DaysUpdCostHosp end
			From [pro].[Products] a
			Left Outer Join [pro].[ProductsErpHos] b On a.ProductID=b.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] c On isnull(b.ProdCliID,case when a.ProductID<70000 then a.ProductID else 0 end)=c.COD
			Left Outer Join [alf].[Laboratories] l On a.LaboratoryID=l.LaboratoryID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where ((a.Active=1 and b.ProdCliID is null 
				and (a.UpdUPrice=0 or a.UCostCli=1 or a.CostCtrlDate>'20240101')
				and a.ProductID<70000)  or isnull(c.ERPCOS,'')<>'')
				and a.ProductID<>80215
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [sal].[uspGetProductsAlfaFiles]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.AlfaBetaID,a.PPriceDate,a.PPrice
			From [pro].[Products] a
			Where a.AlfaBetaID>0 and a.PPriceDate>'20240101'
		Union
		Select AlfaBetaID=b.ProdCliID,a.PPriceDate,a.PPrice
			From [pro].[Products] a
			Left Outer Join [pro].[ProductsErpHos] b On a.ProductID=b.ProductID
			Where a.AlfaBetaID>0 and a.PPriceDate>'20240101' 
				and b.ProdCliID is not null
				and a.AlfaBetaID<>b.ProdCliID
				and a.UpdUPrice=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO