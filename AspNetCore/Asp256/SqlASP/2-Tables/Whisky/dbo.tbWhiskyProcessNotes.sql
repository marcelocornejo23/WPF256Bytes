IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WhiskyProcessNotes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[WhiskyProcessNotes]
GO

CREATE TABLE [dbo].[WhiskyProcessNotes](
	[WhiskyID] [int] NOT NULL,
	[ProcessID] [int] NOT NULL,
	[OrdNum] [int] NOT NULL,
	[Notes] [varchar](max) NOT NULL,
	[Image] [varbynary](max) NULL,
 CONSTRAINT [PK_dbo_WhiskyProcessNotes] PRIMARY KEY CLUSTERED 
([WhiskyID] ASC, [ProcessID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO