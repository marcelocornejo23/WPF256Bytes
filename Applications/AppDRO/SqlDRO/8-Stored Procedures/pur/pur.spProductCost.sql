Create Or Alter Procedure [pur].[uspGetProductCost]
(
	@ProductID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.PListID,a.PListName,a.Units,a.PriceLis,
			a.Disc1,a.Disc2,a.Disc3,a.Disc4,a.QtyIng,a.QtyPay,
			a.PriceFix,a.PricePur,a.PriceUni
			From [pur].[vPricesListProducts] a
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