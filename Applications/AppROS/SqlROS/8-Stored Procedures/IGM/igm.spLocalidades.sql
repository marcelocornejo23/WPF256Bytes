IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[igm].[uspGetLocalidades]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [igm].[uspGetLocalidades]
GO

Create Procedure [igm].[uspGetLocalidades]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CodigoLocalidad,a.Descripcion,a.Active,
			Provincia=case when b.descripcion='SANTA FE' then 'SF'
				when b.descripcion='SAN LUIS' then 'SL' else '' end
			From [WEBRosfar].[igm].[Localidades] a
			Left Outer Join [WebRosfar].[igm].[Provincias] b On a.CodigoProvincia=b.CodigoProvinca
			Where a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO