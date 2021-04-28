IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersSisCauses' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[OrdersSisCauses] SET (SYSTEM_VERSIONING = OFF) 
	END
GO

CREATE TABLE [sal].[OrdersSisCauses](
	[SisCauseID] [gen].[StdCauseID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active] NULL,
	[Type] [char](3) NOT NULL,
	[Enabled] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser] NOT NULL,
	[UpdDate] [dbo].[UpdDate] NULL,
	[CreUser] [dbo].[CreUser] NOT NULL,
	[CreDate] [dbo].[CreDate] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersSisCauses] PRIMARY KEY CLUSTERED 
(	[SisCauseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal_OrdersSisCauses] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersSisCauses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[OrdersSisCauses] ADD  DEFAULT ((1)) FOR [Enabled]
GO

ALTER TABLE [sal].[OrdersSisCauses] ADD  CONSTRAINT [DF_OrdersSisCauses_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO
