Create Or Alter Trigger [alf].[fiUnitTypes] On [alf].[UnitTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [alf].[UnitTypes]
		Set UnitName=case when substring(z.Name,1,12)='UNIDADES DE ' then substring(z.Name,13,18)
			when z.Name='UNIDADES' or z.Name='NO CLASIFICADA' then '' else 
				case when len(rtrim(z.Name))>20 then substring(rtrim(z.Name),1,20) 
				else rtrim(z.Name) end end
			From [alf].[UnitTypes] y,
			(Select UTypeID,Name From Inserted Where rtrim(UnitName)='') z
			Where y.UTypeID=z.UTypeID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
