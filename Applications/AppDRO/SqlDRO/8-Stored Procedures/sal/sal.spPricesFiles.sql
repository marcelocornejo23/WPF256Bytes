Create Or Alter Procedure [sal].[uspGetPricesListProdFiles]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,a.ProductID,ProductName=b.Name,b.Detail,
			Units=case when b.Units=0 then 1 else b.Units end,
			UnitPrice=b.UPrice,b.ReplCost,b.PAdjPrec,a.Disc1,a.Disc2,
			ProdClipID=isnull(c.ProdCliID,a.ProductID),
			ProdClipName=isnull(c.Description,d.NOM),
			Relacionado=case when c.ProdCliID is null then 0 else 1 end
			From [sal].[PricesListProducts] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[ProductsErpHos] c On a.ProductID=c.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] d On a.ProductID=d.COD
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
