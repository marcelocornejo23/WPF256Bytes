IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IvaTasas' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[IvaTasas]
GO

CREATE TABLE [acc].[IvaTasas](
	[IvaTasaID] [acc].[IvaTasaID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[ActiveSal] [bit] NOT NULL,
	[ActivePur] [bit] NOT NULL,
	[IvaTypeID] [tinyint] NOT NULL,
	[IvaBookGral] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.IvaTasas] PRIMARY KEY CLUSTERED 
([IvaTasaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.IvaTasas] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[IvaTasas] ADD CONSTRAINT [DF_IvaTasas_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO