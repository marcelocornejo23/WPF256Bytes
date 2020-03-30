IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WhiskyTasteNotesMouth' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[WhiskyTasteNotesMouth]
GO

CREATE TABLE [dbo].[WhiskyTasteNotesMouth](
	[WhiskyID] [int] NOT NULL,
	[DescriptorID] [int] NOT NULL,
	[Nivel] [int] NOT NULL,
 CONSTRAINT [PK_dbo_WhiskyTasteNotesMouth] PRIMARY KEY CLUSTERED 
([WhiskyID] ASC, [DescriptorID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO