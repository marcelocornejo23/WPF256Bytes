IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Taxes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[Taxes]
GO

CREATE TABLE [acc].[Taxes](
	[TaxID] [acc].[TaxID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[ShortName] [varchar](20) NOT NULL DEFAULT(''),
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[General] [bit] NOT NULL DEFAULT(0),
	[TaxTypeID] [acc].[TaxTypeID] NOT NULL,
	[TaxGroupID] [acc].[TaxGroupID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[ProvinceID] [tinyint] NOT NULL DEFAULT(0),
	[Comprobante] [varchar](100) NOT NULL DEFAULT(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.Taxes] PRIMARY KEY CLUSTERED 
([TaxID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.Taxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[Taxes] ADD CONSTRAINT [DF_Taxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO