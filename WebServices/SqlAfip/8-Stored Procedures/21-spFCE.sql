IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[afi].[uspGetFCEValid]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [afi].[uspGetFCEValid]
GO

Create Procedure [afi].[uspGetFCEValid] 
	(
		@Cuit char(11),@Fecha char(8),
		@Importe money,@UserLog varchar(20),
		@RetVal bit Output
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @RetVal=0
		If (Select Cuit From [afi].[FCEPadron]
			Where Cuit=@Cuit and Active=1) Is Not Null
			Begin
				Declare @Minimo money=(Select Top 1 Importe From [afi].[FCECronograma]
					Where Fecha<=@Fecha Order By Fecha Desc)
				If @Importe>=@Minimo Set @RetVal=1
			End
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[afi].[uspGetFCEOpcionales]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [afi].[uspGetFCEOpcionales]
GO

Create Procedure [afi].[uspGetFCEOpcionales] 
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select id,valor From [afi].[FCEOpcionales]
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
