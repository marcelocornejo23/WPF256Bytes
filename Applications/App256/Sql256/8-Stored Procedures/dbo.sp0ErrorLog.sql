IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspErrorPrint]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspErrorPrint]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspErrorLog]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspErrorLog]
GO

Create Procedure [dbo].[uspErrorPrint]
	(@ErrorID int=0,@RaisError bit=0)
As
Begin
	Set NoCount On
	Declare @ErrorDetail varchar(1000),
		@ErrorSeverity Int=ERROR_SEVERITY(),
		@ErrorState Int=ERROR_STATE()
	Set @ErrorDetail=case when @ErrorID<>0 then 'Error Nº '+
			Right('00000000'+Convert(varchar(8),@ErrorID),8)+', '
			else '' end+
		'Message ' + error_message() +
		', Number '+CONVERT(varchar(50), ERROR_NUMBER())+
		', Severity ' + CONVERT(varchar(5), @ErrorSeverity) +
		', State ' + CONVERT(varchar(5), @ErrorState) + 
		', Procedure ' + ISNULL(ERROR_PROCEDURE(), '-') + 
		', Line ' + CONVERT(varchar(5), ERROR_LINE())	
	-- RaisError=0 se usa en trigger y en stored que son llamados por otros
	-- entonces envia el error hasta la capa superior
    If @RaisError=1 
		Raiserror (@ErrorDetail,@ErrorSeverity,@ErrorState)		
	Else 
		Print @ErrorDetail	
End
GO

Create Procedure [dbo].[uspErrorLog] 
    @ErrorID int output,@UserLog varchar(20)='',@ErrorProcedure nvarchar(126)=''
As                               
Begin
	Set NoCount On
    Begin Try
        If ERROR_NUMBER() IS NULL
            Return	-- no exite error para informar
        If XACT_STATE() = -1
			Begin
				Print 'No Puede Informarse el Error Hasta que la Transaccion Actual se Anule'
				Return
			End
        Insert [dbo].[ErrorLog] 
            (UserLog,ErrorNumber,ErrorSeverity,ErrorState,ErrorProcedure,ErrorLine,ErrorMessage)
	        Values (@UserLog,ERROR_NUMBER(),ERROR_SEVERITY(),ERROR_STATE(),
				Case When ERROR_PROCEDURE() IS NULL OR ERROR_PROCEDURE()='uspErrorPrint' Then 
				Case When OBJECT_NAME(@@PROCID)='uspErrorLog' Then @ErrorProcedure else 
					OBJECT_NAME(@@PROCID) End Else ERROR_PROCEDURE() End,
				ERROR_LINE(),ERROR_MESSAGE())
		Set @ErrorID=@@IDENTITY
    End Try
    Begin Catch
        Print 'No Pudo Informarse el Error, Hubo Una Falla en dbo.ErrorLog: ';
        Execute [dbo].[uspErrorPrint] 
        Return -1;
    End Catch
End
GO
