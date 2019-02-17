IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ConservationTemps' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ConservationTemps]
GO

CREATE TABLE [pro].[ConservationTemps](
	[CTempID] [pro].[CTempID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Note] [varchar](50) NOT NULL DEFAULT(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ConservationTemps] PRIMARY KEY CLUSTERED 
([CTempID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ConservationTemps] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ConservationTemps] ADD CONSTRAINT [DF_ConservationTemps_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO