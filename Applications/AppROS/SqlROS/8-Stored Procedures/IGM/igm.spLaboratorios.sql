IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[igm].[uspGetLaboratorios]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [igm].[uspGetLaboratorios]
GO

Create Procedure [igm].[uspGetLaboratorios]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CodigoLaboratorio,Descripcion,Active
			From [WEBRosfar].[igm].[Laboratorios]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO