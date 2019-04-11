IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBookTypes' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankBookTypes]
GO

CREATE TABLE [fin].[BankBookTypes](
	[TypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](50) NOT NULL,
	[ShortName] [varchar](10) NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankBookTypes] PRIMARY KEY CLUSTERED 
([TypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin_BankBookTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankBookTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankBookTypes] ADD CONSTRAINT [DF_BankBookTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('CHD','CHEQUES DEPOSITADOS')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('CHE','CHEQUES EMITIDOS')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('TRT','TRANSFERENCIAS DE TERCEROS RECIBIDAS')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('TRE','TRANSFERENCIAS EMITIDAS')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('EFD','EFECTIVO DEPOSITADO')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('GAS','GASTOS BANCARIOS')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('IVA','IVA BANCO')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('CPD','CHEQUES PROPIOS DEPOSITADOS')
Insert Into [fin].[BankBookTypes]
	(ShortName,Name) Values ('TPR','TRANSFERENCIAS PROPIAS RECIBIDAS')
GO
