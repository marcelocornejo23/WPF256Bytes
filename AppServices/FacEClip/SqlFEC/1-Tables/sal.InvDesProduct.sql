IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesProds' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvDesProds]
GO

CREATE TABLE [sal].[InvDesProds](
	[DocID] [gen].[DocID] NOT NULL,
	[DisID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ProductID] [pro].[ProductID] NOT NULL,
	[ProdDesc] [varchar](100) NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[LaboratoryName] [varchar](50) NOT NULL,
	[DrugID] [alf].[DrugID] NOT NULL,
	[DrugName] [varchar](50) NOT NULL,
	[Batch] [pro].[Batch] NOT NULL,
	[ExpDate] [char](6) NOT NULL,
	[Obs] [char](1) NOT NULL,
	[Note] [varchar](5) NOT NULL default(''),
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[AverageCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[DiscFinc] [bit] NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL Default(0),
	[IvaTasa] [smallmoney] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvDesProds] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DisID] ASC, [Item] ASC, [ProductID] ASC, [Batch] ASC, [UnitPrice] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvDesProds] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[InvDesProds] ADD CONSTRAINT [DF_InvDesProds_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO