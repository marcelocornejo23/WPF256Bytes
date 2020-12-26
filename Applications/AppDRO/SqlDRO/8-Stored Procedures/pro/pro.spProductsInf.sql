Create Or Alter Procedure [pro].[uspGetProductsInf]
(
	@StockID int,@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--exec [pro].[uspGetProductsInf] 1,0,0,'671','mc'
--exec [pro].[uspGetProductsInf] 1,0,0,'7793742009594','mc'
--exec [pro].[uspGetProductsInf] 1,0,0,'07790375000578','mc'
--exec [pro].[uspGetProductsInf] 1,202,0,'L','mc'
--exec [pro].[uspGetProductsInf] 1,0,0,'644068','mc'
--exec [pro].[uspGetProductsInf] 1,0,4604,'','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.*,
				QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
				QtyDisp=isnull(z.QtyDisp,0)
				From [pro].[vProductsInf] a
				Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
					and z.StockID=@StockID
				Where (@SearchText='' OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
					and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
					and (@DrugID=0 Or @DrugID=a.DrugID)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.*,
						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
						QtyDisp=isnull(z.QtyDisp,0)
						From [pro].[vProductsInf] a
						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
							and z.StockID=@StockID
						Where Convert(int,@SearchText)=a.ProductID
							and a.Enabled=1
							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
				Else
					Select a.*,
						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
						QtyDisp=isnull(z.QtyDisp,0)
						From [pro].[vProductsInf] a
						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
							and z.StockID=@StockID
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and a.Enabled=1
							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pro].[uspGetProductsDrg]
(
	@StockID int,
	@DrugID int,@Power varchar(20),
	@MunitID int,@DosageID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=@StockID
		Where a.DrugID=@DrugID 
			and (a.DosageID=@DosageID or @DosageID=0)
			and (a.MUnitID=@MUnitID or @MUnitID=0)
			and (rtrim(a.Power)=rtrim(@Power) or @Power='')
			and a.Enabled=1 
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sto].[uspGetProdExpDisp]
	(
		@StockID int,@ProductID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select StockID,ProductID,ExpDate,QtyDisp
			From [sto].[ProdExpBatchs]
			Where StockID=@StockID and ProductID=@ProductID
				and QtyDisp>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

