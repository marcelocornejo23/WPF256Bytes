Create Or Alter Procedure [pur].[uspGetProductPrice] 
(
	@ProductID int,@EntityID int,
	@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @DesID=0
			-- agregar PDisc1 y PDisc2 en pro.Products
			Select a.ProductID,UnitPCost=a.LastCost,UnitPrice=a.UPrice,
				Disc1=0,Disc2=0
				From [pro].[Products] a
				Where a.ProductID=@ProductID
		If @DesID>0 and @DesTyp='OC'
			Select a.ProductID,UnitPCost=a.LastCost,
				UnitPrice=b.UnitPrice,
				Disc1=isnull(b.Disc1,0),Disc2=isnull(b.Disc2,0)
				From [pro].[Products] a
				Left Outer Join [pur].[QuoteRequestsDetail] b On a.ProductID=b.ProductID
					and b.DocID=@DesID
				Where a.ProductID=@ProductID
		If @DesID>0 and @DesTyp='PC'
			Select a.ProductID,UnitPCost=a.LastCost,
				UnitPrice=b.UnitPrice,
				Disc1=isnull(b.Disc1,0),Disc2=isnull(b.Disc2,0)
				From [pro].[Products] a
				Left Outer Join [pur].[OrdersDetail] b On a.ProductID=b.ProductID
					and b.DocID=@DesID
				Where a.ProductID=@ProductID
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

Create Or Alter Procedure [pur].[uspGetProductsAlt] 
(
	@ProductID int,@EntityID int,
	@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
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

Create Or Alter Procedure [pur].[uspGetProductsStt] 
(
	@ProductID int,@EntityID int,
	@FacTypeID int,@FacItemID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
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