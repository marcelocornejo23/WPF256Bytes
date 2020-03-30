IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WhiskyBlended' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[WhiskyBlended]
GO

CREATE TABLE [dbo].[WhiskyBlended](
	[WhiskyID] [int] NOT NULL,
	[BlendID] [int] NOT NULL,
	[Percentage] [int] NOT NULL,
 CONSTRAINT [PK_dbo_WhiskyBlended] PRIMARY KEY CLUSTERED 
([WhiskyID] ASC, [BlendID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO