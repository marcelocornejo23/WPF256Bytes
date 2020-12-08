IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AgentTypes' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AgentTypes]
GO


CREATE TABLE [snt].[AgentTypes](
	[ATypeID] [snt].[ATypeID] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Compras] [bit] NOT NULL DEFAULT(0),
	[Ventas] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.AgentTypes] PRIMARY KEY CLUSTERED 
([ATypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_snt.AgentTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.AgentTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[AgentTypes] ADD CONSTRAINT [DF_AgentTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


