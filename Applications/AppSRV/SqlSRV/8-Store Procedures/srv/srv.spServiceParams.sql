IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspGetServiceParams]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspGetServiceParams]
GO

Create Procedure [srv].[uspGetServiceParams]
(
	@ServiceID int,@UserLog varchar(20)
)
With Encryption
As
Begin
	Begin Try
	Select a.ServiceID,Name,a.Prioridad,a.Testing,
		a.LogResponse,a.InProcess,a.Automatic,
		b.Email,b.NotifyOk,b.NotifyErr,b.NotifyLog,
		c.ParamName,ParamValue=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',c.ParamValue))
		From [srv].[Services] a
		Left Outer Join [srv].[Notifications] b On a.ServiceID=b.ServiceID
		Left Outer Join [srv].[ServiceParams] c On a.ServiceID=c.ServiceID
		Where a.ServiceID=@ServiceID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

