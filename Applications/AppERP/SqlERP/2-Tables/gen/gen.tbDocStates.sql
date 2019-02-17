IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocStates' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[DocStates]
GO

CREATE TABLE [gen].[DocStates](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.DocStates] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [UpdDate] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_gen.DocStates] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[DocStates] ADD  CONSTRAINT [DF_DocStates_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO