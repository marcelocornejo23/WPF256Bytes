Create Or Alter Procedure [sto].[uspGetProductStock]
(
	@ProductID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.StockID,StockName=b.Name,a.ProductID,a.Units,
			a.WStoCon,a.WStoEti,a.WStoSer,a.WStoSnt,a.WStoRep,a.WStoRev,a.WStoAut,a.WStoMan,
			a.WRetDec,a.WRetDes,a.WRetDev,a.WRetFal,a.WRetIng,a.WRetRdv,a.WRetSnt,a.WRetSnv,
			a.QtySRes,a.QtySSeg,a.QtySAdj,a.QtyPMan,a.QtyPAut,a.QtyDisp,
			a.QtyPOrd,a.QtySOrd,a.QtySMin,a.QtySFal
			From [sto].[ProductStock] a
			Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
			Where a.ProductID=@ProductID
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO