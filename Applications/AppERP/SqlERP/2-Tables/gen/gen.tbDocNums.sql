IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocNums' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[DocNums]
GO

CREATE TABLE [gen].[DocNums](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL DEFAULT (''),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL DEFAULT (1),
	[Active] [bit] NOT NULL DEFAULT (1),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.DocNums] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocLet] ASC, [Doc] ASC, [DocPto] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.DocNums] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[DocNums] ADD  CONSTRAINT [DF_DocNums_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO