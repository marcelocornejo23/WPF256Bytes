IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AmountGroups' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[AmountGroups]
GO
CREATE TABLE [gen].[AmountGroups](
	[AmountID] [gen].[AmountID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.AmountGroups] PRIMARY KEY CLUSTERED 
([AmountID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.AmountGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[AmountGroups] ADD CONSTRAINT [DF_AmountGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Set Identity_Insert [gen].[AmountGroups] On
Insert Into [gen].[AmountGroups]
	(AmountID,Name) Values (1,'FACTURACION MENSUAL')
Insert Into [gen].[AmountGroups]
	(AmountID,Name) Values (2,'SALDO EN CUENTA CORRIENTE')
Set Identity_Insert [gen].[AmountGroups] Off
GO