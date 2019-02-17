IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AdmDocTypes]
GO

CREATE TABLE [sal].[AdmDocTypes](
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[IsRequired] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AdmDocTypes] PRIMARY KEY CLUSTERED 
([AdmDocID] ASC, [CustTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdmDocTypes] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[AdmDocTypes] ADD  CONSTRAINT [DF_AdmDocTypes_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO
