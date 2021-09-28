IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[srv].[iServiceLogs]'))
	Drop Trigger [srv].[iServiceLogs]
GO

Create Trigger [srv].[iServiceLogs] On [srv].[ServiceLogs] For Insert
As
Begin
	Set NoCount On
	Begin Try
		Update [srv].[Services]
			Set LogDate=b.LogDate,LogParams=b.Params,
				LogResponse=b.Response,LogProcOk=ProcOk
			From [srv].[Services] a,
			(Select ServiceID,Params,Response,ProcOK,LogDate
				From inserted) b 
			Where a.ServiceID=b.ServiceID
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO
