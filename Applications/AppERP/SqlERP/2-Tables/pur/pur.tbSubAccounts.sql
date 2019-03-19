IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SubAccounts' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SubAccounts]
GO

CREATE TABLE [pur].[SubAccounts](
	[SuppPayID] [pur].[SupplierID] NOT NULL,
	[SuppInvID] [pur].[SupplierID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SubAccounts] PRIMARY KEY CLUSTERED 
([SuppPayID] ASC, [SuppInvID] ASC, [InvTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SubAccounts] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[SubAccounts] ADD CONSTRAINT [DF_SubAccounts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
