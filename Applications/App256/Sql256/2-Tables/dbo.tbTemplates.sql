IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TemplateDetails' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[TemplateDetails]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Templates' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Templates]
GO

CREATE TABLE [dbo].[Templates](
	[TemplateID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](50) NOT NULL,
	[MenuID] [int] NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Template] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Template] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Template] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Templates] ADD CONSTRAINT [DF_dbo.Templates_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [dbo].[TemplateDetails](
	[TemplateID] [int] NOT NULL,
	[PageNo] [tinyint] NOT NULL default(0),
	[OrdNum] [tinyint] NOT NULL,
	[Field] [Varchar](30) NOT NULL,
	[Label] [Varchar](30) NOT NULL,
	[AssemblyName] [Varchar](60) NOT NULL default (''),
	[ClassName] [Varchar](60) NOT NULL,
	[StyleName] [Varchar](60) NOT NULL,
	[CntAddRow] [bit] NOT NULL default (1),
	[CntVerticalOrientation] [bit] NOT NULL default (1),
	[CntIsRequired] [bit] NOT NULL default (0),
	[CntIsGridQuery] [bit] NOT NULL default (0),
	[CntTipNote] [Varchar](200) NOT NULL default (''),
	[CntIsReadOnly] [bit] NOT NULL default (0),
	[LblWidth] [int] NOT NULL default(100),
	[LblFontSize] [tinyint] NOT NULL default(11),
	[LblAlignment] [Varchar](7) NOT NULL default ('Justify'),
	[LblFontStyle] [Varchar](50) NOT NULL default ('Italic'),
	[LblForeGround] [Varchar](20) NOT NULL default ('Black'),
	[LblBackGround] [Varchar](20) NOT NULL default ('Transparent'),
	[ValWidth] [int] NOT NULL default(200),
	[ValFontSize] [tinyint] NOT NULL default(11),
	[ValBinding] [bit] NOT NULL default (1),
	[TxtAlignment] [Varchar](6) NOT NULL default ('Left'),
	[TxtCharacterCasing] [Varchar](6) NOT NULL default ('Normal'),
	[TxtDataType] [Varchar](20) NOT NULL default (''),
	[TxtMask] [Varchar](20) NOT NULL default (''),
	[TxtMaxLength] [int] NOT NULL default(0),
	[TxtStringFormatEnabled] [Varchar](20) NOT NULL default (''),
	[TxtStringFormatDisabled] [Varchar](20) NOT NULL default (''),
	[TxtValidationRule] [Varchar](50) NOT NULL default (''),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.TemplateDetails] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC, [Field] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.TemplateDetails] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 ) ON [PRIMARY]
GO

ALTER TABLE [dbo].[TemplateDetails] ADD CONSTRAINT [DF_dbo.TemplateDetails_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [dbo].[TemplateDetails]
   ADD CONSTRAINT FK_dboTemplateDetails_dboTemplates_Cascade
   FOREIGN KEY (TemplateID) REFERENCES [dbo].[Templates](TemplateID) ON DELETE CASCADE
GO
