IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentTypes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[PaymentTypes]
GO

CREATE TABLE [acc].[PaymentTypes](
	[PayTypeID] [acc].[PayTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[LimCred] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.PaymentTypes] PRIMARY KEY CLUSTERED 
([PayTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.PaymentTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[PaymentTypes] ADD CONSTRAINT [DF_PaymentTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
