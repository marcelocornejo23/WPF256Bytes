IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LimCredDocs' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[LimCredDocs]
GO

CREATE TABLE [sal].[LimCredDocs](
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[AmountInv] [gen].[Amount] NOT NULL,
	[AmountCre] [gen].[Amount] NOT NULL,
	[AmountVal] [gen].[Amount] NOT NULL,
	[AmountPen] [gen].[Amount] NOT NULL,
	[AmountPev] [gen].[Amount] NOT NULL,
	[PerTol] [smallmoney] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.LimCredDocs] PRIMARY KEY CLUSTERED 
	([Doc] ASC, [DocPto] ASC, [DocNum] ASC, [CustomerID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.LimCredDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[LimCredDocs] ADD CONSTRAINT [DF_LimCredDocs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
