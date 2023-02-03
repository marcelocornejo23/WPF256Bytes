Create Or Alter Procedure [sto].[uspGetProductsSto]
(
	@StockID int,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,StockName=isnull(b.name,''),
			Unids=c.Units,DosageName=isnull(d.name,''),
			DosageComp=case when isnull(d.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),c.DosageID),3) else d.DosageComp end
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
			Unids=c.Units,DosageName=isnull(d.name,''),
			DosageComp=case when isnull(d.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),c.DosageID),3) else d.DosageComp end
			From [sto].[ProdExpBatchs] a
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [alf].[DosageForms] d On c.DosageID=d.DosageID
			Where a.StockID=@StockID and a.ProductID=@ProductID
				and (a.Units<>0 
				or WStoCon<>0 or WStoSnt<>0 or WStoRep<>0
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



