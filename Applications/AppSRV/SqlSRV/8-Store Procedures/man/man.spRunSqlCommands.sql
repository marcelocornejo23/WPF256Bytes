Create or Alter Procedure [man].[uspRunSqlCommands]
As
Begin
	Declare @TextCommand varchar(1000)
	Declare C_JOBCURSOR Cursor For
		Select TextCommand From [man].[SQLCommands]
	Open C_JOBCURSOR
	Fetch Next From C_JOBCURSOR Into @TextCommand
	While @@FETCH_STATUS=0
		BegiN
			Exec (@TextCommand)
			Fetch Next From C_JOBCURSOR Into @TextCommand
		End
	Close C_JOBCURSOR
	Deallocate C_JOBCURSOR
End
GO
