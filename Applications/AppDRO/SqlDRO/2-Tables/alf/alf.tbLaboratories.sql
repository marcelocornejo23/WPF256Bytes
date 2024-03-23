IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Laboratories' AND TABLE_SCHEMA = 'alf')
    DROP TABLE  [alf].[Laboratories]
GO
CREATE TABLE [alf].[Laboratories](
	[LaboratoryID] [alf].[LaboratoryID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[SupplierID] [pur].[SupplierID] NOT NULL DEFAULT(0),
	[SuppInvID] [pur].[SupplierID] NOT NULL DEFAULT(0),
	[DaysUpdCostTroq] [int] NOT NULL DEFAULT (0),
	[DaysUpdCostHosp] [int] NOT NULL DEFAULT (0),
	[Disc1] [smallmoney] NOT NULL default(0),
	[Disc2] [smallmoney] NOT NULL default(0),
	[Disc3] [smallmoney] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_alf.Laboratories] PRIMARY KEY CLUSTERED 
([LaboratoryID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
-- CONSTRAINT [UN_alf.Laboratories] UNIQUE NONCLUSTERED 
--(	[Name] ASC
--)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
--	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
) ON [PRIMARY]
GO

