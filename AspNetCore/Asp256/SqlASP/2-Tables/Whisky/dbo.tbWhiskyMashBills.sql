IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WhiskyMashBills' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[WhiskyMashBills]
GO

CREATE TABLE [dbo].[WhiskyMashBills](
	[WhiskyID] [int] NOT NULL,
	[CerealID] [int] NOT NULL,
	[Percentage] [int] NOT NULL,
 CONSTRAINT [PK_dbo_WhiskyMashBills] PRIMARY KEY CLUSTERED 
([WhiskyID] ASC, [CerealID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO