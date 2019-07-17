IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppEmails' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[AppEmails]
GO

CREATE TABLE [gen].[AppEmails](
	[InfTyp] [char](1) NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[EntityID] [int] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.AppEmails] PRIMARY KEY CLUSTERED 
	([InfTyp[ ASC, [DocTyp] ASC, [EntityID] ASC, [Email] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_gen.AppEmails] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[AppEmails] ADD  CONSTRAINT [DF_AppEmails_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO