IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'GciasRegimenes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[GciasRegimenes]
GO

CREATE TABLE [acc].[GciasRegimenes](
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[Name] [char](30) NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.GciasRegimenes] PRIMARY KEY CLUSTERED 
([GciaTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.GciasRegimenes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[GciasRegimenes] ADD CONSTRAINT [DF_GciasRegimenes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
