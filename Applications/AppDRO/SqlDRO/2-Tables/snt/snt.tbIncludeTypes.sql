IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncludeTypes' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[IncludeTypes]
GO

CREATE TABLE [snt].[IncludeTypes](
	[ITypeID] [snt].[ITypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.IncludeTypes] PRIMARY KEY CLUSTERED 
([ITypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.IncludeTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[IncludeTypes] ADD CONSTRAINT [DF_IncludeTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
