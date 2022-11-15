Create or Alter Procedure [pur].[uspGetReceivingsDoc]
(
	@IngID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetReceivingsDoc] 0,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [pur].[vDocReceivings]
			Where DocID in 
				(Select a.DocID 
					From [pur].[Receivings] a
					Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A' and b.Controlled=0
						and a.DocID In (
						Select a.DocID 
							From [pur].[Receivings] a
							Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
							Where a.StdID<>'A' and b.Incidence=1
						)
					Group By a.DocID)
				and (@IngID=0 or @IngID=DocID)
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
