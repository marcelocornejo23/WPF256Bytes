IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Holidays' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Holidays]
GO

CREATE TABLE [gen].[Holidays](
	[HolidayID] [date] NOT NULL,
	[Name] [char](30) NOT NULL,
	[Bank] bit Not null default(1),
	[Logistic] bit Not Null default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Holidays] PRIMARY KEY CLUSTERED 
([HolidayID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Holidays] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Holidays] ADD CONSTRAINT [DF_Holidays_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO