Create Or Alter Procedure [sal].[uspGetPricesListProdFiles]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,a.ProductID,ProductName=b.Name,b.Detail,b.Units,
			UnitPrice=b.UPrice,b.ReplCost,b.PAdjPrec,a.Disc1,a.Disc2,
			ProdClipID=c.ProdCliID,ProdClipName=c.Description
			From [sal].[PricesListProducts] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[ProductsErpHos] c On a.ProductID=c.ProductID
			Where PListID>0 and c.ProdCliID is not null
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
		Select PListID,CustomerID,CustomerName=Name
			From [sal].[vCustomersBase]
			Where PListID>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
