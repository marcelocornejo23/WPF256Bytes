IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_manJobsFailure_manJobs_Cascade')
	ALTER TABLE [man].[JobsFailure] DROP CONSTRAINT [FK_manJobsFailure_manJobs_Cascade]	
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Jobs' AND TABLE_SCHEMA = 'man')
    DROP TABLE  [man].[Jobs]
GO
CREATE TABLE [man].[Jobs]
(
	[JobID] [int] NOT NULL Identity(1,1),
	[JobIDGuid] [uniqueidentifier] NOT NULL,
	[Name] [nvarchar](128) NOT NULL,
	[CategoryName] [varchar](100) NOT NULL,
	[IsEnabled] [bit] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[UpdDateUtc] [datetime] NULL,
	[CreDateUtc] [datetime] NOT NULL,
 CONSTRAINT [PK_man.Jobs] PRIMARY KEY CLUSTERED 
([JobID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'JobsFailure' AND TABLE_SCHEMA = 'man')
    DROP TABLE  [man].[JobsFailure]
GO
CREATE TABLE [man].[JobsFailure]
(
	[JobFailureID] [int] NOT NULL Identity(1,1),
	[JobID] [int] NOT NULL,
	[AgentInstanceID] [int] NOT NULL,
	[StartTimeUtc] [datetime] NOT NULL,
	[FailureTimeUtc] [datetime] NOT NULL,
	[FailurepMsg] [varchar](max) NOT NULL,
	[FailureStepID] [int] NOT NULL,
	[FailureStepName] [varchar](250) NOT NULL,
	[FailureStepMsg] [varchar](max) NOT NULL,
	[FailureStepSeverity] [int] NOT NULL,
	[FailureStepMsgID] [int] NOT NULL,
	[RetriesAttempted] [int] NOT NULL,
	[HasEmailBeenSentToOperator] [bit] NOT NULL,
 CONSTRAINT [PK_man.JobsFailures] PRIMARY KEY CLUSTERED 
([JobFailureID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_manJobsFailure_manJobs_Cascade')
	ALTER TABLE [man].[JobsFailure] DROP CONSTRAINT [FK_manJobsFailure_manJobs_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Jobs' AND TABLE_SCHEMA = 'man') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'JobsFailure' AND TABLE_SCHEMA = 'man')
	BEGIN
		ALTER TABLE [man].[JobsFailure]
		   ADD CONSTRAINT FK_manJobsFailure_manJobs_Cascade
		   FOREIGN KEY (JobID) REFERENCES [man].[Jobs](JobID) ON DELETE CASCADE
	END
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_man.JobsFailure_JobID' 
    AND object_id = OBJECT_ID('[man].[JobsFailure]'))
	DROP INDEX [IN_man.JobsFailure_JobID] ON [man].[JobsFailure]
CREATE NONCLUSTERED INDEX [IN_man.JobsFailure_JobID]
	ON [man].[JobsFailure] ([JobID])
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_man.JobsFailure_AgentInstanceID' 
    AND object_id = OBJECT_ID('[man].[JobsFailure]'))
	DROP INDEX [IN_man.JobsFailure_AgentInstanceID] ON [man].[JobsFailure]
CREATE NONCLUSTERED INDEX [IN_man.JobsFailure_AgentInstanceID]
	ON [man].[JobsFailure] ([AgentInstanceID])
GO



