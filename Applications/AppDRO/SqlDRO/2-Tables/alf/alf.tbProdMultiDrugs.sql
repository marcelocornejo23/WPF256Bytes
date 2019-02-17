IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdMultiDrugs' AND TABLE_SCHEMA = 'alf')
    DROP TABLE  [alf].[ProdMultiDrugs]
GO

CREATE TABLE [alf].[ProdMultiDrugs](
	[AlfaBetaID] [alf].[AlfaBetaID]  NOT NULL,
	[MDrugID] [alf].[MDrugID]  NOT NULL,
	[Power] [alf].[Power] NOT NULL DEFAULT (''),
	[MUnitID] [alf].[MUnitID] NOT NULL DEFAULT (0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_alf.ProdMultiDrugs] PRIMARY KEY CLUSTERED 
([AlfaBetaID] ASC,[MDrugID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_alf.ProdMultiDrugs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [alf].[ProdMultiDrugs] ADD CONSTRAINT [DF_ProdMultiDrugs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

