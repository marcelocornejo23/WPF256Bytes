IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Whiskys' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Whiskys]
GO

CREATE TABLE [dbo].[Whiskys](
	[WhiskyID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[DistilleryID] [int] NOT NULL,
	[TypeID] [int]  NOT NULL,
	[ColorID] [int] NOT NULL,
	[VisualNotes] [varchar](200) NULL,
	[TasteNotesNose] [varchar](200) NULL,
	[TasteNotesMouth] [varchar](200) NULL,
	[TasteNotesFinish] [varchar](200)NULL,
	[Note] [varchar](max) NULL,
	[ABV] [varchar](10) NOT NULL,
	[Age] [varchar](10) NOT NULL,
	[BarrelID] [int]  NOT NULL,
	[BarrelNotes] [varchar](200) NULL,
	[BarrelFinishID] [int]  NULL,
	[BarrelFinishNotes] [varchar](200) NULL,
	[LogoImage] [varbynary](max) NULL,
	[MainImage] [varbynary](max) NULL,
 CONSTRAINT [PK_dbo_Whiskys] PRIMARY KEY CLUSTERED 
([WhiskyID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

