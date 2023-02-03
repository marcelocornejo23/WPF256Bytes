IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DosageForms' AND TABLE_SCHEMA = 'alf')
    DROP TABLE  [alf].[DosageForms]
GO

CREATE TABLE [alf].[DosageForms](
	[DosageID] [alf].[DosageID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UnitName] [varchar](30) NOT NULL DEFAULT(''),
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[DosageComp] [varchar](300) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_alf.DosageForms] PRIMARY KEY CLUSTERED 
([DosageID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_alf.DosageForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [alf].[DosageForms] ADD CONSTRAINT [DF_DosageForms_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO