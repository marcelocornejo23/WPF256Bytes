EXEC msdb.dbo.sp_send_dbmail @recipients='marcelo.cornejo@256bytes.com.ar',
	@profile_name='SQL256Bytes',@subject='test email',@body='test email',
	@body_format = 'HTML' 
GO
