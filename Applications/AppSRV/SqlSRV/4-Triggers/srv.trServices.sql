IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[srv].[dServices]'))
	Drop Trigger [srv].[dServices]
GO

Create Trigger [srv].[dServices] On [srv].[Services] For Delete
As
Begin
	Set NoCount On
	Begin Try
		Delete From [srv].[ServiceParams] Where ServiceID In
			(Select ServiceID From Deleted)
		Delete From [srv].[Notifications] Where ServiceID In
			(Select ServiceID From Deleted)
		Delete From [srv].[ServiceLogs] Where ServiceID In
			(Select ServiceID From Deleted)
		Delete From [srv].[ServiceProcess] Where ServiceID In
			(Select ServiceID From Deleted)
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO
