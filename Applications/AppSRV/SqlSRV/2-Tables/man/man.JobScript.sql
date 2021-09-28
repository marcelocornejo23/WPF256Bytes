USE msdb;
GO
 
DECLARE @jobId BINARY(16);
 
EXEC msdb.dbo.sp_add_job @job_name=N'Jobs Failure Collection and Notification',
		@enabled=1,
		@notify_level_eventlog=0,
		@notify_level_email=2,
		@notify_level_netsend=0,
		@notify_level_page=0,
		@delete_level=0,
		@description=N'No description available.',
		@category_name=N'[Uncategorized (Local)]',
		@owner_login_name=N'sa',
		@notify_email_operator_name=N'MarceloCornejo', @job_id = @jobId OUTPUT;
 
EXEC msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Monitor Job Failures',
		@step_id=1,
		@cmdexec_success_code=0,
		@on_success_action=1,
		@on_success_step_id=0,
		@on_fail_action=2,
		@on_fail_step_id=0,
		@retry_attempts=0,
		@retry_interval=0,
		@os_run_priority=0, @subsystem=N'TSQL',
		@command=N'EXEC [256SRV].[man].[uspMonitorJobFailures]',
		@database_name=N'256SRV',
		@flags=0;
 
EXEC msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1;
 
EXEC msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'Every 5 Minutes', 
		@enabled=1, 
		@freq_type=4, 
		@freq_interval=1, 
		@freq_subday_type=4, 
		@freq_subday_interval=5, 
		@freq_relative_interval=0, 
		@freq_recurrence_factor=0, 
		@active_start_date=20180208, 
		@active_end_date=99991231, 
		@active_start_time=100, 
		@active_end_time=59;
 
EXEC msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)';
GO
