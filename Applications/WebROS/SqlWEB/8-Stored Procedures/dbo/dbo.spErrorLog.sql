ALTER Procedure [dbo].[uspErrorPrint]
As
Begin
	Set NoCount On
    -- Print error information. 
    Print 'Error ' + CONVERT(varchar(50), ERROR_NUMBER()) +
          ', Severity ' + CONVERT(varchar(5), ERROR_SEVERITY()) +
          ', State ' + CONVERT(varchar(5), ERROR_STATE()) + 
          ', Procedure ' + ISNULL(ERROR_PROCEDURE(), '-') + 
          ', Line ' + CONVERT(varchar(5), ERROR_LINE())
    Print ERROR_MESSAGE()
End
GO

ALTER Procedure [dbo].[uspErrorRais] 
As
Begin
    Set NoCount On
	Declare @ErrorMessage Nvarchar(4000) 
    Declare @ErrorSeverity Int 
    Declare @ErrorState Int 
    Select 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();
    -- Use RAISERROR inside the CATCH block to return error
    -- information about the original error that caused
    -- execution to jump to the CATCH block.
    Raiserror (@ErrorMessage, -- Message text.
               @ErrorSeverity, -- Severity.
               @ErrorState -- State.
               )
End
GO

ALTER Procedure [dbo].[uspErrorLog] 
    @ErrorLogID [int] = 0 OutPut 
As                               
Begin
	Set NoCount On
    -- Output parameter value of 0 indicates that error information was not logged
    Set @ErrorLogID = 0
    Begin Try
        -- Return if there is no error information to log
        If ERROR_NUMBER() IS NULL
            Return
        -- Return if inside an uncommittable transaction.
        -- Data insertion/modification is not allowed when 
        -- a transaction is in an uncommittable state.
        If XACT_STATE() = -1
        Begin
            Print 'Cannot log error since the current transaction is in an uncommittable state. ' 
                + 'Rollback the transaction before executing uspLogError in order to '
				+ 'successfully log error information.'
            Return
        End
        Insert [dbo].[ErrorLog] 
            (
            [UserName], 
            [ErrorNumber], 
            [ErrorSeverity], 
            [ErrorState], 
            [ErrorProcedure], 
            [ErrorLine], 
            [ErrorMessage]
            ) 
        Values
            (
            CONVERT(sysname, CURRENT_USER), 
            ERROR_NUMBER(),
            ERROR_SEVERITY(),
            ERROR_STATE(),
            ERROR_PROCEDURE(),
            ERROR_LINE(),
            ERROR_MESSAGE()
            )
        -- Pass back the ErrorLogID of the row inserted
        Set @ErrorLogID = @@IDENTITY;
    End Try
    Begin Catch
        Print 'An error occurred in stored procedure dbo.ErrorLog: ';
        Execute [dbo].[uspErrorPrint];
        Return -1;
    End Catch
End
GO
