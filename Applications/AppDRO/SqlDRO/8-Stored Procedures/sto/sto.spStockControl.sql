Create Or Alter Procedure [sto].[uspGetStockControl] 
(
	@StockID int,@WarehID int,
	@ProductID int,@CTempID int,
	@UserLog varchar(20)
)
--Exec [sto].[uspGetStockControl]  1,5,37370,0,'MC'
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.StockID,a.StockName,a.WarehID,a.WarehName,a.CTempID,a.CTempName,
			a.ProductID,a.ProductName,a.Detail,a.BatchID,a.BatchName,a.VtoDate,
			a.SerialID,a.TraceCode,a.LabelCode,Serialized=1,a.Active,a.UnitItem
			From [pro].[vProdSerials] a
			Where a.StockID=@StockID 
				and a.WarehID=@WarehID
				and a.Active=1
				and (@ProductID=0 or a.ProductID=@ProductID)
				and (@CTempID=0 or a.CTempID=@CTempID)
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

