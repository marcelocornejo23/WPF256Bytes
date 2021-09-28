Create or Alter Procedure [man].[uspMonitorJobFailures]
(
	@minutes_to_monitor SMALLINT = 1440
)
As
Begin
	Set Nocount On;
	-- Determine UTC offset so that all times can easily be converted to UTC.
	Declare @utc_offset int;
	Select @utc_offset = -1 * DATEDIFF(HOUR, GETUTCDATE(), GETDATE());
		
	-- First, collect list of SQL Server agent jobs and update ours as needed.
	-- Update our jobs data With any changes since the last update time.
	Merge Into [256SRV].[man].[Jobs] As Target
		Using (Select a.job_id As JobIDGuid,
				a.name As Name,
				a.date_created As CreDateUtc,
				a.date_modified As UpdDateUtc,
				a.enabled As IsEnabled,
				0 AS IsDeleted,
				ISNULL(b.name, '') As CategoryName
				From [msdb].[dbo].[sysJobs] a
				Left Join [msdb].[dbo].[syscategories] b On a.category_id=b.category_id) As Source
		On (Source.JobIDGuid = Target.JobIDGuid)
		When Not Matched By Target
			Then Insert (JobIDGuid,Name,CreDateUtc,UpdDateUtc,IsEnabled,IsDeleted,CategoryName)
				Values (Source.JobIDGuid,Source.Name,Source.CreDateUtc,Source.UpdDateUtc,
				Source.IsEnabled,Source.IsDeleted,Source.CategoryName)
		When Matched And Source.UpdDateUtc > Target.UpdDateUtc
			Then Update Set Name=Source.Name,CreDateUtc=Source.CreDateUtc,
							UpdDateUtc=Source.UpdDateUtc,
							IsEnabled=Source.IsEnabled,
							IsDeleted=Source.IsDeleted,
							CategoryName=Source.CategoryName;
	Update [256SRV].[man].[Jobs]
		Set IsEnabled=0,IsDeleted=1
		From [256SRV].[man].[Jobs] a
		Left Outer Join [msdb].[dbo].[sysJobs] b On a.JobIDGuid=b.job_id
		Where b.job_id Is Null;

	-- Find all recent job failures and log them in the target log table.
	With CTE_NORMALIZE_DATETIME_DATA AS (
		Select
			sysjobhistory.job_id AS sql_server_agent_job_id_guid,
			CAST(sysjobhistory.run_date AS Varchar(MAX)) AS run_date_string, 
			REPLICATE('0', 6 - LEN(CAST(sysjobhistory.run_time AS Varchar(MAX)))) + CAST(sysjobhistory.run_time AS Varchar(MAX)) AS run_time_string,
			REPLICATE('0', 6 - LEN(CAST(sysjobhistory.run_duration AS Varchar(MAX)))) + CAST(sysjobhistory.run_duration AS Varchar(MAX)) AS run_duration_string,
			sysjobhistory.run_status,
			sysjobhistory.message,
			sysjobhistory.instance_id
		From msdb.dbo.sysjobhistory With (NOLOCK)
		Where sysjobhistory.run_status = 0
		AND sysjobhistory.step_id = 0),
	CTE_GENERATE_DATETIME_DATA AS (
		Select
			CTE_NORMALIZE_DATETIME_DATA.sql_server_agent_job_id_guid,
			CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_date_string, 5, 2) + '/' + SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_date_string, 7, 2) + '/' + SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_date_string, 1, 4) AS DATETIME) +
			CAST(STUFF(STUFF(CTE_NORMALIZE_DATETIME_DATA.run_time_string, 5, 0, ':'), 3, 0, ':') AS DATETIME) AS job_start_datetime,
			CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_duration_string, 1, 2) AS INT) * 3600 +
				CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_duration_string, 3, 2) AS INT) * 60 + 
				CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_duration_string, 5, 2) AS INT) AS job_duration_seconds,
			CASE CTE_NORMALIZE_DATETIME_DATA.run_status
				When 0 Then 'Failure'
				When 1 Then 'Success'
				When 2 Then 'Retry'
				When 3 Then 'Canceled'
				ELSE 'Unknown'
			END AS job_status,
			CTE_NORMALIZE_DATETIME_DATA.message,
			CTE_NORMALIZE_DATETIME_DATA.instance_id
		From CTE_NORMALIZE_DATETIME_DATA)
	Select
		CTE_GENERATE_DATETIME_DATA.sql_server_agent_job_id_guid,
		DATEADD(HOUR, @utc_offset, CTE_GENERATE_DATETIME_DATA.job_start_datetime) AS job_start_time_utc,
		DATEADD(HOUR, @utc_offset, DATEADD(SECOND, ISNULL(CTE_GENERATE_DATETIME_DATA.job_duration_seconds, 0), CTE_GENERATE_DATETIME_DATA.job_start_datetime)) AS job_failure_time_utc,
		ISNULL(CTE_GENERATE_DATETIME_DATA.message, '') AS job_failure_message,
		CTE_GENERATE_DATETIME_DATA.instance_id
	INTO #job_failure
	From CTE_GENERATE_DATETIME_DATA
	Where DATEADD(HOUR, @utc_offset, CTE_GENERATE_DATETIME_DATA.job_start_datetime) > DATEADD(MINUTE, -1 * @minutes_to_monitor, GETUTCDATE());

	With CTE_NORMALIZE_DATETIME_DATA AS (
		Select
			sysjobhistory.job_id AS sql_server_agent_job_id_guid,
			CAST(sysjobhistory.run_date AS Varchar(MAX)) AS run_date_string, 
			REPLICATE('0', 6 - LEN(CAST(sysjobhistory.run_time AS Varchar(MAX)))) + CAST(sysjobhistory.run_time AS Varchar(MAX)) AS run_time_string,
			REPLICATE('0', 6 - LEN(CAST(sysjobhistory.run_duration AS Varchar(MAX)))) + CAST(sysjobhistory.run_duration AS Varchar(MAX)) AS run_duration_string,
			sysjobhistory.run_status,
			sysjobhistory.step_id,
			sysjobhistory.step_name,
			sysjobhistory.message,
			sysjobhistory.retries_attempted,
			sysjobhistory.sql_severity,
			sysjobhistory.sql_message_id,
			sysjobhistory.instance_id
		From msdb.dbo.sysjobhistory With (NOLOCK)
		Where sysjobhistory.run_status = 0
		AND sysjobhistory.step_id > 0),
	CTE_GENERATE_DATETIME_DATA AS (
		Select
			CTE_NORMALIZE_DATETIME_DATA.sql_server_agent_job_id_guid,
			CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_date_string, 5, 2) + '/' + SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_date_string, 7, 2) + '/' + SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_date_string, 1, 4) AS DATETIME) +
			CAST(STUFF(STUFF(CTE_NORMALIZE_DATETIME_DATA.run_time_string, 5, 0, ':'), 3, 0, ':') AS DATETIME) AS job_start_datetime,
			CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_duration_string, 1, 2) AS INT) * 3600 +
				CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_duration_string, 3, 2) AS INT) * 60 + 
				CAST(SUBSTRING(CTE_NORMALIZE_DATETIME_DATA.run_duration_string, 5, 2) AS INT) AS job_duration_seconds,
			CASE CTE_NORMALIZE_DATETIME_DATA.run_status
				When 0 Then 'Failure'
				When 1 Then 'Success'
				When 2 Then 'Retry'
				When 3 Then 'Canceled'
				ELSE 'Unknown'
			END AS job_status,
			CTE_NORMALIZE_DATETIME_DATA.step_id,
			CTE_NORMALIZE_DATETIME_DATA.step_name,
			CTE_NORMALIZE_DATETIME_DATA.message,
			CTE_NORMALIZE_DATETIME_DATA.retries_attempted,
			CTE_NORMALIZE_DATETIME_DATA.sql_severity,
			CTE_NORMALIZE_DATETIME_DATA.sql_message_id,
			CTE_NORMALIZE_DATETIME_DATA.instance_id
		From CTE_NORMALIZE_DATETIME_DATA)
	Select
		CTE_GENERATE_DATETIME_DATA.sql_server_agent_job_id_guid,
		DATEADD(HOUR, @utc_offset, CTE_GENERATE_DATETIME_DATA.job_start_datetime) AS job_start_time_utc,
		DATEADD(HOUR, @utc_offset, DATEADD(SECOND, ISNULL(CTE_GENERATE_DATETIME_DATA.job_duration_seconds, 0), CTE_GENERATE_DATETIME_DATA.job_start_datetime)) AS job_failure_time_utc,
		CTE_GENERATE_DATETIME_DATA.step_id AS job_failure_step_number,
		ISNULL(CTE_GENERATE_DATETIME_DATA.message, '') AS job_step_failure_message,
		CTE_GENERATE_DATETIME_DATA.sql_severity AS job_step_severity,
		CTE_GENERATE_DATETIME_DATA.retries_attempted,
		CTE_GENERATE_DATETIME_DATA.step_name,
		CTE_GENERATE_DATETIME_DATA.sql_message_id,
		CTE_GENERATE_DATETIME_DATA.instance_id
	INTO #job_step_failure
	From CTE_GENERATE_DATETIME_DATA
	Where DATEADD(HOUR, @utc_offset, CTE_GENERATE_DATETIME_DATA.job_start_datetime) > DATEADD(MINUTE, -1 * @minutes_to_monitor, GETUTCDATE());

	-- Get jobs that failed due to failed steps.
	With CTE_FAILURE_STEP AS (
		Select *,
			Row_Number() Over (Partition By job_step_failure.sql_server_agent_job_id_guid, job_step_failure.job_failure_time_utc Order By job_step_failure.job_failure_step_number Desc) AS recent_step_rank
		From #job_step_failure job_step_failure)
	Insert Into [256SRV].[man].[JobsFailure]
		(JobID,AgentInstanceID,StartTimeUtc,FailureTimeUtc,FailureStepID,FailureStepName,FailurepMsg,
			FailureStepMsg,FailureStepSeverity,FailureStepMsgID,RetriesAttempted,HasEmailBeenSentToOperator)
	Select
		b.JobID,
		CTE_FAILURE_STEP.instance_id,
		job_failure.job_start_time_utc,
		CTE_FAILURE_STEP.job_failure_time_utc,
		CTE_FAILURE_STEP.job_failure_step_number,
		CTE_FAILURE_STEP.step_name AS job_failure_step_name,
		job_failure.job_failure_message,
		CTE_FAILURE_STEP.job_step_failure_message,
		CTE_FAILURE_STEP.job_step_severity,
		CTE_FAILURE_STEP.sql_message_id AS job_step_message_id,
		CTE_FAILURE_STEP.retries_attempted,
		0 AS has_email_been_sent_to_operator
	From #job_failure job_failure
	Inner Join [256SRV].[man].[Jobs] b
	ON job_failure.sql_server_agent_job_id_guid = b.JobIDGuid
	Inner Join CTE_FAILURE_STEP
	ON job_failure.sql_server_agent_job_id_guid = CTE_FAILURE_STEP.sql_server_agent_job_id_guid
	AND job_failure.job_failure_time_utc = CTE_FAILURE_STEP.job_failure_time_utc
	Where CTE_FAILURE_STEP.recent_step_rank = 1
	AND CTE_FAILURE_STEP.instance_id NOT IN (Select AgentInstanceID From [256SRV].[man].[JobsFailure]);

	-- Get jobs that failed Without any failed steps.
	Insert Into [256SRV].[man].[JobsFailure]
		(JobID,AgentInstanceID,StartTimeUtc,FailureTimeUtc,FailureStepID,FailureStepName,FailurepMsg,
			FailureStepMsg,FailureStepSeverity,FailureStepMsgID,RetriesAttempted,HasEmailBeenSentToOperator)
	Select
		b.JobID,
		job_failure.instance_id,
		job_failure.job_start_time_utc,
		job_failure.job_failure_time_utc,
		0 AS job_failure_step_number,
		'' AS job_failure_step_name,
		job_failure.job_failure_message,
		'' AS job_step_failure_message,
		-1 AS job_step_severity,
		-1 AS job_step_message_id,
		0 AS retries_attempted,
		0 AS has_email_been_sent_to_operator
	From #job_failure job_failure
	Inner Join [256SRV].[man].[Jobs] b
	ON job_failure.sql_server_agent_job_id_guid = b.JobIDGuid
	Where job_failure.instance_id NOT IN (Select AgentInstanceID From [256SRV].[man].[JobsFailure])
	AND NOT EXISTS (Select * From #job_step_failure job_step_failure Where job_failure.sql_server_agent_job_id_guid = job_step_failure.sql_server_agent_job_id_guid	AND job_failure.job_failure_time_utc = job_step_failure.job_failure_time_utc);
	
	-- Get job steps that failed, but for jobs that succeeded.
	With CTE_FAILURE_STEP AS (
		Select
			*,
			ROW_NUMBER() OVER (PARTITION BY job_step_failure.sql_server_agent_job_id_guid, job_step_failure.job_failure_time_utc Order By job_step_failure.job_failure_step_number Desc) AS recent_step_rank
		From #job_step_failure job_step_failure)
	Insert Into [256SRV].[man].[JobsFailure]
		(JobID,AgentInstanceID,StartTimeUtc,FailureTimeUtc,FailureStepID,FailureStepName,FailurepMsg,
			FailureStepMsg,FailureStepSeverity,FailureStepMsgID,RetriesAttempted,HasEmailBeenSentToOperator)
	Select
		b.JobID,
		CTE_FAILURE_STEP.instance_id,
		CTE_FAILURE_STEP.job_start_time_utc,
		CTE_FAILURE_STEP.job_failure_time_utc,
		CTE_FAILURE_STEP.job_failure_step_number,
		CTE_FAILURE_STEP.step_name AS job_failure_step_name,
		'' AS job_failure_message,
		CTE_FAILURE_STEP.job_step_failure_message,
		CTE_FAILURE_STEP.job_step_severity,
		CTE_FAILURE_STEP.sql_message_id AS job_step_message_id,
		CTE_FAILURE_STEP.retries_attempted,
		0 AS has_email_been_sent_to_operator
	From CTE_FAILURE_STEP
	Inner Join [256SRV].[man].[Jobs] b
	ON CTE_FAILURE_STEP.sql_server_agent_job_id_guid = b.JobIDGuid
	LEFT JOIN #job_failure job_failure
	ON job_failure.sql_server_agent_job_id_guid = CTE_FAILURE_STEP.sql_server_agent_job_id_guid
	AND job_failure.job_failure_time_utc = CTE_FAILURE_STEP.job_failure_time_utc
	Where CTE_FAILURE_STEP.recent_step_rank = 1
	AND job_failure.sql_server_agent_job_id_guid IS NULL
	AND CTE_FAILURE_STEP.instance_id NOT IN (Select AgentInstanceID From [256SRV].[man].[JobsFailure]);

	DECLARE @profile_name Varchar(50),@email_to_address Varchar(200);
	Select @profile_name=AgentProfileName,@email_to_address=JobsMonitorEmail
		From [256SRV].[man].[Parameters]
	DECLARE @email_subject Varchar(MAX);
	DECLARE @email_body Varchar(MAX);
	DECLARE @job_failure_count INT;
	Select
		@job_failure_count = COUNT(*)
	From [256SRV].[man].[JobsFailure]
	Where HasEmailBeenSentToOperator = 0;

	-- Send an email to an operator if any new errors are found.
	IF EXISTS (Select * From [256SRV].[man].[JobsFailure] Where HasEmailBeenSentToOperator=0)
	BEGIN
		Select @email_subject = 'Failed Job Alert: ' + ISNULL(@@SERVERNAME, CAST(SERVERPROPERTY('ServerName') AS Varchar(MAX)));
		Select @email_body = 'At least one failure has occurred on ' + ISNULL(@@SERVERNAME, CAST(SERVERPROPERTY('ServerName') AS Varchar(MAX))) + ':
<html><body><table border=1>
<tr>
	<th colspan="6" bgcolor="#F29C89" align="left">Total Failed Jobs: ' + CAST(@job_failure_count AS Varchar(MAX)) + '</th>
</tr>
<tr>
	<th bgcolor="#F29C89">Job Name</th>
	<th bgcolor="#F29C89">Server Job Start Time</th>
	<th bgcolor="#F29C89">Server Job Failure Time</th>
	<th bgcolor="#F29C89">Failure Step Name</th>
	<th bgcolor="#F29C89">Job Failure Message</th>
	<th bgcolor="#F29C89">Job Step Failure Message</th>
</tr>';
		Select @email_body = @email_body + CAST((Select CAST(b.Name AS Varchar(MAX)) AS 'td', '',
			CAST(DATEADD(HOUR, -1 * @utc_offset, a.StartTimeUtc) AS Varchar(MAX)) AS 'td', '',
			CAST(DATEADD(HOUR, -1 * @utc_offset, a.FailureTimeUtc) AS Varchar(MAX)) AS 'td', '',
			a.FailureStepName AS 'td', '',
			a.FailurepMsg AS 'td', '',
			a.FailureStepMsg AS 'td'
		From [256SRV].[man].[JobsFailure] a
		Inner Join [256SRV].[man].[Jobs] b On a.JobID=b.JobID
		Where a.HasEmailBeenSentToOperator=0
		Order By a.FailureTimeUtc Asc
		FOR XML PATH('tr'), ELEMENTS) AS Varchar(MAX));

		Select @email_body = @email_body + '</table></body></html>';
		Select @email_body = REPLACE(@email_body, '<td>', '<td valign="top">');

		EXEC msdb.dbo.sp_send_dbmail
			@profile_name = @profile_name,
			@recipients = @email_to_address,
			@subject = @email_subject,
			@body_format = 'html',
			@body = @email_body;

		Update [256SRV].[man].[JobsFailure]
			Set HasEmailBeenSentToOperator=1
			From [256SRV].[man].[JobsFailure]
			Where HasEmailBeenSentToOperator=0;
	END

	DROP TABLE #job_step_failure;
	DROP TABLE #job_failure;
END
GO
