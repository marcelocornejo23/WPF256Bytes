Create Or Alter Procedure [sal].[uspGetProductPrice] 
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
			Select a.ProductID,UnitPCost=a.LastCost,UnitPrice=a.UPrice,
				Disc1=isnull(b.Disc1,0),Disc2=isnull(b.Disc2,0)
				From [pro].[Products] a
				Left Outer Join [sal].[PricesListProducts] b On a.ProductID=b.ProductID
					and b.PListID=(Select b.PListID
					From [sal].[FacTypesEnt] a
					Left Outer Join [sal].[FacCommercials] b On a.FacComID=b.FacComID
					Where a.EntityID=@EntityID and a.FacTypeID=@FacTypeID
						and a.FacItemID=@FacItemID)
				Where a.ProductID=@ProductID
		If @DesID>0 and @DesTyp='PR'
			Select a.ProductID,UnitPCost=a.LastCost,
				UnitPrice=case when b.FixPrice=1 then b.UnitPrice else a.UPrice end,
				Disc1=isnull(b.Disc1,0),Disc2=isnull(b.Disc2,0)
				From [pro].[Products] a
				Left Outer Join [sal].[BudGetsDetail] b On a.ProductID=b.ProductID
					and b.DocID=@DesID
				Where a.ProductID=@ProductID
		If @DesID>0 and @DesTyp='LI'
			Select a.ProductID,UnitPCost=a.LastCost,
				UnitPrice=b.UnitPrice,
				Disc1=isnull(b.Disc1,0),Disc2=isnull(b.Disc2,0)
				From [pro].[Products] a
				Left Outer Join [sal].[TendersDetail] b On a.ProductID=b.ProductID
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

Create Or Alter Procedure [sal].[uspGetProductsAlt] 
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

Create Or Alter Procedure [sal].[uspGetProductsStt] 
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