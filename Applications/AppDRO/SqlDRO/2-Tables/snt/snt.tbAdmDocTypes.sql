IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocTypes' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AdmDocTypes]
GO

CREATE TABLE [snt].[AdmDocTypes](
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[ATypeID] [snt].[ATypeID] NOT NULL,
	[IsRequired] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.AdmDocTypes] PRIMARY KEY CLUSTERED 
([AdmDocID] ASC, [ATypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.AdmDocTypes] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [snt].[AdmDocTypes] ADD  CONSTRAINT [DF_AdmDocTypes_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO
