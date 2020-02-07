IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspGetClientesValoresPend]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspGetClientesValoresPend] 
GO

Create Procedure [dbf].[uspGetClientesValoresPend] 
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,Amount=isnull(b.Amount,0)
			From [256DRO].[sal].[Customers] a
			Left Outer Join (Select b.CustomerID,Amount=sum(a.Amount)
				From[256DRO].[fin].[CheckTBook] a
				Left Outer Join [256DRO].[sal].[Payments] b On a.DocIDI=b.DocID
				Where a.DocIDO=0 and a.StdID<>'R'
					and b.DocID is not null
				Group By b.CustomerID) b On a.CustomerID=b.CustomerID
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
