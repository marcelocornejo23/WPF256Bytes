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

Create Or Alter Procedure [sto].[uspGetProductsSto]
(
	@StockID int,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,StockName=isnull(b.name,''),
			Unids=c.Units,DosageName=isnull(d.name,'')
			From [sto].[ProductStock] a
			Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [alf].[DosageForms] d On c.DosageID=d.DosageID
			Where a.StockID=@StockID and a.ProductID=@ProductID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sto].[uspGetProductsExp]
(
	@StockID int,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,
			Unids=c.Units,DosageName=isnull(d.name,'')
			From [sto].[ProdExpBatchs] a
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [alf].[DosageForms] d On c.DosageID=d.DosageID
			Where a.StockID=@StockID and a.ProductID=@ProductID
				and (a.Units<>0 or WStoCon<>0 or WStoEti<>0 
				or WStoSer<>0 or WStoSnt<>0 or WStoRep<>0
				or WStoRev<>0 or WStoAut<>0 or WRetDev<>0
				or WRetSnv<>0 or WRetDec<>0 or WRetDes<>0
				or WRetFal<>0 or WRetIng<>0 or WRetRdv<>0
				or WRetSnt<>0 or WStoMan<>0 or QtySRes<>0
				or QtySSeg<>0 or QtySAdj<>0 or QtyPMan<>0
				or QtyPAut<>0 or QtyDisp<>0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO



