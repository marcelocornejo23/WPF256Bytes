IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UpdPrices' AND TABLE_SCHEMA = 'alf')
    DROP TABLE  [alf].[UpdPrices]
GO

CREATE TABLE [alf].[UpdPrices](
	[AlfaBetaID] [alf].[AlfaBetaID] NOT NULL,
	[PPriceDate] [date] NOT NULL,
	[PPrice] [money] NOT NULL,
	[FileName] [gen].[FileName],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_alf.UpdPrices] PRIMARY KEY CLUSTERED 
([AlfaBetaID] ASC, [PPriceDate] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_alf.UpdPrices] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [alf].[UpdPrices] ADD CONSTRAINT [DF_UpdPrices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO