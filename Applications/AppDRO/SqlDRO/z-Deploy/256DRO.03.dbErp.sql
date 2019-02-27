Create Schema gen
GO
Create Schema acc
GO
Create Schema fin
GO
Create Schema pur
GO
Create Schema sal
GO
Create Schema qms
GO

CREATE TYPE [acc].[AccountID] FROM [char](7) NOT NULL
CREATE TYPE [acc].[SubDiaID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[IvaID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[GciaTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[IngBTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[TaxID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[EntryID] FROM [int] NOT NULL
CREATE TYPE [acc].[CUIT] FROM [char](11) NOT NULL
CREATE TYPE [acc].[IngBInsc] FROM [char](10) NOT NULL	-- 021-229953-5 
CREATE TYPE [acc].[GciaInsc] FROM [char](10) NOT NULL
CREATE TYPE [acc].[PayTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[IvaTasaID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[TaxGroupID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[TaxTypeID] FROM [tinyint] NOT NULL
GO

CREATE TYPE [acc].[Cai] FROM [char](14) NOT NULL
CREATE TYPE [acc].[CaiExp] FROM [smalldatetime] NULL
GO

EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[AccountID]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[Cuit]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[GciaInsc]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[IngBInsc]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[Cai]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[IvaID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[GciaTypeID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[IngBTypeID]'
GO

CREATE TYPE [fin].[BankID] FROM [smallint] NOT NULL
CREATE TYPE [fin].[CashID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[CurrencyID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[BTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[BExpID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[TTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[CheckNum] FROM [char](8) NOT NULL
CREATE TYPE [fin].[TBankID] FROM [int] NOT NULL
CREATE TYPE [fin].[CheckID] FROM [int] NOT NULL
CREATE TYPE [fin].[CBU] FROM [char](22) NOT NULL
CREATE TYPE [fin].[AliasCBU] FROM [char](20) NOT NULL
CREATE TYPE [fin].[BankAccount] FROM [char](16) NOT NULL


EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[fin].[BankAccount]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[fin].[CBU]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[fin].[AliasCBU]'
GO

CREATE TYPE [gen].[DocTyp] FROM [char](2) NOT NULL
CREATE TYPE [gen].[Detour] FROM [char](1) NOT NULL
CREATE TYPE [gen].[DetourID] FROM [int] NOT NULL
CREATE TYPE [gen].[DetourTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[TicketID] FROM [int] NOT NULL
CREATE TYPE [gen].[Ticket] FROM [char](1) NOT NULL
CREATE TYPE [gen].[Severity] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[AdmDocID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[RegionID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[ProvinceID] FROM [char](2) NOT NULL
CREATE TYPE [gen].[CityID] FROM [int] NOT NULL
CREATE TYPE [gen].[PostalCode] FROM [varchar](8) NULL
CREATE TYPE [gen].[State] FROM [char](1) NOT NULL
CREATE TYPE [gen].[StdID] FROM [char](1) NOT NULL
CREATE TYPE [gen].[StdWFlowID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[StdCauseID] FROM [int] NOT NULL
CREATE TYPE [gen].[DocID] FROM [int] NOT NULL
CREATE TYPE [gen].[DocAccount] FROM [char](15) NOT NULL
CREATE TYPE [gen].[Doc] FROM [char](2) NOT NULL
CREATE TYPE [gen].[DocLet] FROM [char](1) NOT NULL
CREATE TYPE [gen].[DocPto] FROM [int] NOT NULL
CREATE TYPE [gen].[DocNum] FROM [int] NOT NULL
CREATE TYPE [gen].[DocDate] FROM [smalldatetime] NOT NULL
CREATE TYPE [gen].[DocTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[Amount] FROM [money] NOT NULL 
CREATE TYPE [gen].[InvTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[FacTypeID] FROM [int] NOT NULL
CREATE TYPE [gen].[Closed] FROM [bit] NOT NULL 
CREATE TYPE [gen].[ManageID] FROM [int] NOT NULL
CREATE TYPE [gen].[AmountID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[FileTypeID] FROM [int] NOT NULL
CREATE TYPE [gen].[FileID] FROM [int] NOT NULL
GO


CREATE TYPE [gen].[AddressStreet] From [varchar](80) NOT NULL 
CREATE TYPE [gen].[AddressNumber] From [varchar](10) NOT NULL
CREATE TYPE [gen].[AddressFloor] From [tinyint] NOT NULL
CREATE TYPE [gen].[AddressDepto] From [varchar](10) NOT NULL
CREATE TYPE [gen].[AddressNote] From [varchar](200) NOT NULL
GO


CREATE TYPE [gen].[Email] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Phone] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Fax] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Contact] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Schedule] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Note] From [varchar](250) NOT NULL
GO


EXEC sys.sp_bindefault @defname=N'[dbo].[dflBit]', @objname=N'[dbo].[Active]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[State]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[StdID]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[gen].[StdWFlowID]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[gen].[StdCauseID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[gen].[RegionID]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[AddressStreet]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[AddressNumber]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[gen].[AddressFloor]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[AddressDepto]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[AddressNote]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[PostalCode]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[Email]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[Phone]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[Fax]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[Contact]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[Schedule]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[Note]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[gen].[Amount]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflBit]', @objname=N'[gen].[Closed]' 
GO

CREATE TYPE [pur].[SupplierID] FROM [int] NOT NULL
CREATE TYPE [pur].[SuppTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [pur].[SuppGroupID] FROM [tinyint] NOT NULL
GO

CREATE TYPE [sal].[CustomerID] FROM [int] NOT NULL
CREATE TYPE [sal].[CustTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [sal].[CustGroupID] FROM [tinyint] NOT NULL
GO

CREATE TYPE [qms].[Complaint] FROM [char](1) NOT NULL
CREATE TYPE [qms].[ComplaintID] FROM [int] NOT NULL
CREATE TYPE [qms].[ComplaintTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [qms].[Detour] FROM [char](1) NOT NULL
CREATE TYPE [qms].[DetourID] FROM [int] NOT NULL
CREATE TYPE [qms].[DetourTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [qms].[Ticket] FROM [char](1) NOT NULL
CREATE TYPE [qms].[TicketID] FROM [int] NOT NULL
CREATE TYPE [qms].[TicketTypeID] FROM [tinyint] NOT NULL
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[Accounts]
GO

CREATE TABLE [acc].[Accounts](
	[AccountID] [acc].[AccountID] NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Entries] [bit] NOT NULL default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.Accounts] PRIMARY KEY CLUSTERED 
([AccountID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.Accounts] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[Accounts] ADD CONSTRAINT [DF_Accounts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IngBrutosTypes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[IngBrutosTypes]
GO

CREATE TABLE [acc].[IngBrutosTypes](
	[IngBTypeID] [acc].[IngBTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.IngBrutosTypes] PRIMARY KEY CLUSTERED 
([IngBTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.IngBrutosTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[IngBrutosTypes] ADD CONSTRAINT [DF_IngBrutosTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InscGciasTypes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[InscGciasTypes]
GO

CREATE TABLE [acc].[InscGciasTypes](
	[GciaTypeID] [acc].[GciaTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.InscGciasTypes] PRIMARY KEY CLUSTERED 
([GciaTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.InscGciasTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[InscGciasTypes] ADD CONSTRAINT [DF_InscGciasTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Iva' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[Iva]
GO

CREATE TABLE [acc].[Iva](
	[IvaID] [acc].[IvaID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.Iva] PRIMARY KEY CLUSTERED 
([IvaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_acc.Iva] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.Iva] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[Iva] ADD CONSTRAINT [DF_Iva_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IvaTasas' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[IvaTasas]
GO

CREATE TABLE [acc].[IvaTasas](
	[IvaTasaID] [acc].[IvaTasaID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[ActiveSal] [bit] NOT NULL,
	[ActivePur] [bit] NOT NULL,
	[IvaTypeID] [tinyint] NOT NULL,
	[IvaBookGral] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.IvaTasas] PRIMARY KEY CLUSTERED 
([IvaTasaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.IvaTasas] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[IvaTasas] ADD CONSTRAINT [DF_IvaTasas_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IvaTasaTypes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[IvaTasaTypes]
GO

CREATE TABLE [acc].[IvaTasaTypes](
	[IvaTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.IvaTasaTypes] PRIMARY KEY CLUSTERED 
([IvaTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.IvaTasaTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[IvaTasaTypes] ADD CONSTRAINT [DF_IvaTasaTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SubDialy' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[SubDialy]
GO

CREATE TABLE [acc].[SubDialy](
	[SubDiaID] [acc].[SubDiaID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[EntryNo] [acc].[EntryID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.SubDialy] PRIMARY KEY CLUSTERED 
([SubDiaID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_acc.SubDialy] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.SubDialy] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[SubDialy] ADD CONSTRAINT [DF_SubDialy_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Taxes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[Taxes]
GO

CREATE TABLE [acc].[Taxes](
	[TaxID] [acc].[TaxID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[ShortName] [varchar](20) NOT NULL DEFAULT(''),
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[General] [bit] NOT NULL DEFAULT(0),
	[TaxTypeID] [acc].[TaxTypeID] NOT NULL,
	[TaxGroupID] [acc].[TaxGroupID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.Taxes] PRIMARY KEY CLUSTERED 
([TaxID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.Taxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[Taxes] ADD CONSTRAINT [DF_Taxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxGroups' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxGroups]
GO

CREATE TABLE [acc].[TaxGroups](
	[TaxGroupID] [acc].[TaxGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxGroups] PRIMARY KEY CLUSTERED 
([TaxGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_acc.TaxGroups] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxGroups] ADD CONSTRAINT [DF_TaxGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxTypes' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxTypes]
GO

CREATE TABLE [acc].[TaxTypes](
	[TaxTypeID] [acc].[TaxTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxTypes] PRIMARY KEY CLUSTERED 
([TaxTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_acc.TaxTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxTypes] ADD CONSTRAINT [DF_TaxTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankAccounts' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankAccounts]
GO

CREATE TABLE [fin].[BankAccounts](
	[BankID] [fin].[BankID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[CityID] [gen].[CityID] NOT NULL,
	[BankAccount] [fin].[BankAccount] NOT NULL,	
	[CBU] [fin].[CBU] NOT NULL,
	[AliasCBU] [fin].[AliasCBU] NOT NULL,
	[CurrencyID] [fin].[CurrencyID] NOT NULL,
	[BTypeID] [fin].[BTypeID] NOT NULL,	
	[AccountID] [acc].[AccountID] NOT NULL,
	[AccPDebID] [acc].[AccountID] NOT NULL,
	[AccPCreID] [acc].[AccountID] NOT NULL,
	[AccPTraID] [acc].[AccountID] NOT NULL,
	[Ich] [bit] NOT NULL default(0),
	[Hsa] [tinyint] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankAccounts] PRIMARY KEY CLUSTERED 
([BankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin.BankAccounts] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankAccounts] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankAccounts] ADD CONSTRAINT [DF_BankAccounts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BanksAccountTypes' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BanksAccountTypes]
GO

CREATE TABLE [fin].[BankAccountTypes](
	[BTypeID] [fin].[BTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankAccountTypes] PRIMARY KEY CLUSTERED 
([BTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin_BankAccountTypess] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankAccountTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankAccountTypes] ADD CONSTRAINT [DF_BankAccountTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpenses' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankExpenses]
GO

CREATE TABLE [fin].[BankExpenses](
	[BExpID] [fin].[BExpID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Iva] [bit] NOT NULL,
	[Ich] [bit] NOT NULL,
	[Cal] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankExpenses] PRIMARY KEY CLUSTERED 
([BExpID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankExpenses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankExpenses] ADD CONSTRAINT [DF_BankExpenses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Banks' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Banks]
GO

CREATE TABLE [fin].[Banks](
	[BankID] [fin].[BankID] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.Banks] PRIMARY KEY CLUSTERED 
([BankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin_Banks] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.Banks] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[Banks] ADD CONSTRAINT [DF_Banks_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cash' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Cash]
GO

CREATE TABLE [fin].[Cash](
	[CashID] [fin].[CashID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[CurrencyID] [fin].[CurrencyID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.Cash] PRIMARY KEY CLUSTERED 
([CashID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin_Cash] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.Cash] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[Cash] ADD CONSTRAINT [DF_Cash_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Currencies' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Currencies]
GO

CREATE TABLE [fin].[Currencies](
	[CurrencyID] [fin].[CurrencyID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Currency] [varchar](5) NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.Currencies] PRIMARY KEY CLUSTERED 
([CurrencyID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.Currencies] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[Currencies] ADD CONSTRAINT [DF_Currencies_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = '[TransfTypes' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransfTypes]
GO

CREATE TABLE [fin].[TransfTypes](
	[TTypeID] [fin].[TTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[BExpID] [fin].[BExpID] NOT NULL,
	[Ich] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransfTypes] PRIMARY KEY CLUSTERED 
([TTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin_TransfTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransfTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[TransfTypes] ADD CONSTRAINT [DF_TransfTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[AdmDocs]
GO

CREATE TABLE [gen].[AdmDocs](
	[AdmDocID] [gen].[AdmDocID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.AdmDocs] PRIMARY KEY CLUSTERED 
([AdmDocID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.AdmDocs] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[AdmDocs] ADD  CONSTRAINT [DF_AdmDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[AppDocs]
GO

CREATE TABLE [gen].[AppDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[Name] [varchar](120) NOT NULL,
	[DocType] [varchar](20) NOT NULL,
	[PrintFormName] [varchar](20) NOT NULL DEFAULT('GENERAL'),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.AppDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_gen.AppDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[AppDocs] ADD  CONSTRAINT [DF_AppDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocNums' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[DocNums]
GO

CREATE TABLE [gen].[DocNums](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL DEFAULT (1),
	[Active] [bit] NOT NULL DEFAULT (1),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.DocNums] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocLet] ASC, [DocPto] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.DocNums] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[DocNums] ADD  CONSTRAINT [DF_DocNums_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocStates' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[DocStates]
GO

CREATE TABLE [gen].[DocStates](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.DocStates] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [UpdDate] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_gen.DocStates] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[DocStates] ADD  CONSTRAINT [DF_DocStates_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Documents' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Documents]
GO

CREATE TABLE [gen].[Documents](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[YDocDate] [char](2) NOT NULL,
	[EntityID] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Documents] PRIMARY KEY CLUSTERED 
(	[DocID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Documents] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_gen.Documents.Password] UNIQUE NONCLUSTERED 
(	[Doc] ASC,
	[YDocDate] ASC,
	[EntityID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Documents] ADD  CONSTRAINT [DF_Documents_EntityID]  DEFAULT ((0)) FOR [EntityID]
GO
ALTER TABLE [gen].[Documents] ADD  CONSTRAINT [DF_Documents_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Provinces' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Provinces]
GO

CREATE TABLE [gen].[Provinces](
	[ProvinceID]  [gen].[ProvinceID] NOT NULL,
	[Name] [char](30) NOT NULL,
	[RegionID] [gen].[RegionID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Provinces] PRIMARY KEY CLUSTERED 
([ProvinceID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_gen.Provinces] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Provinces] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Provinces] ADD CONSTRAINT [DF_Provinces_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Regions' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Regions]
GO
CREATE TABLE [gen].[Regions](
	[RegionID] [gen].[RegionID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Regions] PRIMARY KEY CLUSTERED 
([RegionID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_gen.Regions] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Regions] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Regions] ADD CONSTRAINT [DF_Regions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdCauseDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauses' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdCauses]
GO

CREATE TABLE [gen].[StdCauses](
	[StdCauseID] [gen].[StdCauseID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.StdCauses] PRIMARY KEY CLUSTERED 
(	[StdCauseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
  CONSTRAINT [UN_gen_StdCauses] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.StdCauses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[StdCauses] ADD  CONSTRAINT [DF_StdCauses_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [gen].[StdCauseDocs](
	[StdCauseID] [gen].[StdCauseID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[StdD] [bit] NULL,
	[StdR] [bit] NULL,
	[StdP] [bit] NULL,
	[StdC] [bit] NULL,
	[StdA] [bit] NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.StdCauseDocs] PRIMARY KEY CLUSTERED 
(	[StdCauseID] ASC, [DocTyp] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.StdCauseDocs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[StdCauseDocs] ADD  CONSTRAINT [DF_StdCauseDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdAppDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdAppDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdDocs]
GO

CREATE TABLE [gen].[StdDocs](
	[StdID] [gen].[StdID] NOT NULL,
	[Name] [char](20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.StdDocs] PRIMARY KEY CLUSTERED 
(	[StdID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
  CONSTRAINT [UN_gen_StdDocs] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.StdDocs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdWFlows' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[StdWFlows]
GO

CREATE TABLE [gen].[StdWFlows](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[StdWFlowID] [gen].[StdWFlowID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[OrdNum] [tinyint] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.StdWFlows] PRIMARY KEY CLUSTERED 
(	[DocTyp] ASC, [StdWFlowID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
  CONSTRAINT [UN_gen_StdWFlows] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.StdWFlows] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[StdWFlows] ADD  CONSTRAINT [DF_StdWFlows_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountManagementDocs' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AccountManagementDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountManagement' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AccountManagement]
GO

CREATE TABLE [pur].[AccountManagement](
	[ManageID] [gen].[ManageID] IDENTITY(1,1) NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[State] [gen].[State],
	[Note] [gen].[Note] NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AccountManagement] PRIMARY KEY CLUSTERED 
	([ManageID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AccountManagement] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AccountManagement] ADD CONSTRAINT [DF_AccountManagement_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [pur].[AccountManagementDocs](
	[ManageID] [gen].[ManageID] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AccountManagementDocs] PRIMARY KEY CLUSTERED 
	([ManageID] ASC,[DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AccountManagementDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AccountManagementDocs] ADD CONSTRAINT [DF_pAccountManagementDocs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AdmDocTypes]
GO

CREATE TABLE [pur].[AdmDocTypes](
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[IsRequired] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AdmDocTypes] PRIMARY KEY CLUSTERED 
([AdmDocID] ASC, [SuppTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdmDocTypes] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[AdmDocTypes] ADD  CONSTRAINT [DF_AdmDocTypes_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[InvTypes]
GO

CREATE TABLE [pur].[InvTypes](
	[InvTypeID] [gen].[InvTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvTypes] PRIMARY KEY CLUSTERED 
([InvTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.InvTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvTypes] ADD CONSTRAINT [DF_InvTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroups' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroups]
GO
CREATE TABLE [pur].[SupplierGroups](
	[SuppGroupID] [pur].[SuppGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroups] PRIMARY KEY CLUSTERED 
([SuppGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroups] ADD CONSTRAINT [DF_SupplierGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupUser' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupUser]
GO
CREATE TABLE [pur].[SupplierGroupUser](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserLevelID] [tinyint] NOT NULL default (0),
	[UserID] [int] NOT NULL default (0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupUser] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [UserGroupID] ASC, [UserLevelID] ASC, [UserID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupUser] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupUser] ADD CONSTRAINT [DF_SupplierGroupUser_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupInvT' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupInvT]
GO
CREATE TABLE [pur].[SupplierGroupInvT](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupInvT] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [InvTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupInvT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupInvT] ADD CONSTRAINT [DF_SupplierGroupInvT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupSupT' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupSupT]
GO
CREATE TABLE [pur].[SupplierGroupSupT](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupSupT] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [SuppTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupSupT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupSupT] ADD CONSTRAINT [DF_SupplierGroupSupT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupPayT' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupPayT]
GO
CREATE TABLE [pur].[SupplierGroupPayT](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupPayT] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [PayTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupPayT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupPayT] ADD CONSTRAINT [DF_SupplierGroupPayT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupProv' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupProv]
GO
CREATE TABLE [pur].[SupplierGroupProv](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupProv] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [ProvinceID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupProv] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupProv] ADD CONSTRAINT [DF_SupplierGroupProv_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupCity' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupCity]
GO
CREATE TABLE [pur].[SupplierGroupCity](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupCity] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [CityID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupCity] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupCity] ADD CONSTRAINT [DF_SupplierGroupCity_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupAmoG' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupAmoG]
GO
CREATE TABLE [pur].[SupplierGroupAmoG](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[AmountID] [gen].[AmountID] NOT NULL,
	[AmountMin] [money] NOT NULL default(0),
	[AmountMax] [money] NOT NULL default(0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupAmoG] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [AmountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupAmoG] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupAmoG] ADD CONSTRAINT [DF_SupplierGroupAmoG_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupSupp]
GO
CREATE TABLE [pur].[SupplierGroupSupp](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupSupp] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [SupplierID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupSupp] ADD CONSTRAINT [DF_SupplierGroupSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierTypes]
GO

CREATE TABLE [pur].[SupplierTypes](
	[SuppTypeID] [pur].[SuppTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierTypes] PRIMARY KEY CLUSTERED 
([SuppTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur_SupplierTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[SupplierTypes] ADD CONSTRAINT [DF_SupplierTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ComplaintDocs' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[ComplaintDocs]
GO

CREATE TABLE [qms].[ComplaintDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ComplaintID] [qms].[ComplaintID],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.ComplaintDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [ComplaintID] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_qms.ComplaintDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [qms].[ComplaintDocs] ADD  CONSTRAINT [DF_ComplaintDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ComplaintTypes' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[ComplaintTypes]
GO

CREATE TABLE [qms].[ComplaintTypes](
	[ComplaintTypeID] [qms].[ComplaintTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.ComplaintTypes] PRIMARY KEY CLUSTERED 
([ComplaintTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_qms_ComplaintTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.ComplaintTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[ComplaintTypes] ADD CONSTRAINT [DF_ComplaintTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DetourDocs' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[DetourDocs]
GO

CREATE TABLE [qms].[DetourDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DetourID] [qms].[DetourID],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.DetourDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [DetourID] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_qms.DetourDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [qms].[DetourDocs] ADD  CONSTRAINT [DF_DetourDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DetourTypes' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[DetourTypes]
GO

CREATE TABLE [qms].[DetourTypes](
	[DetourTypeID] [qms].[DetourTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.DetourTypes] PRIMARY KEY CLUSTERED 
([DetourTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_qms_DetourTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.DetourTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[DetourTypes] ADD CONSTRAINT [DF_DetourTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TicketDocs' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[TicketDocs]
GO

CREATE TABLE [qms].[TicketDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[TicketID] [qms].[TicketID],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.TicketDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [TicketID] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_qms.TicketDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [qms].[TicketDocs] ADD  CONSTRAINT [DF_TicketDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TicketTypes' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[TicketTypes]
GO

CREATE TABLE [qms].[TicketTypes](
	[TicketTypeID] [qms].[TicketTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.TicketTypes] PRIMARY KEY CLUSTERED 
([TicketTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_qms_TicketTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.TicketTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[TicketTypes] ADD CONSTRAINT [DF_TicketTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountManagementDocs' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccountManagementDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountManagement' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccountManagement]
GO

CREATE TABLE [sal].[AccountManagement](
	[ManageID] [gen].[ManageID] IDENTITY(1,1) NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[State] [gen].[State],
	[Note] [gen].[Note] NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccountManagement] PRIMARY KEY CLUSTERED 
	([ManageID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccountManagement] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccountManagement] ADD CONSTRAINT [DF_sAccountManagement_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sal].[AccountManagementDocs](
	[ManageID] [gen].[ManageID] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccountManagementDocs] PRIMARY KEY CLUSTERED 
	([ManageID] ASC,[DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccountManagementDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccountManagementDocs] ADD CONSTRAINT [DF_sAccountManagementDocs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroups' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroups]
GO
CREATE TABLE [sal].[CustomerGroups](
	[CustGroupID] [sal].[CustGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroups] PRIMARY KEY CLUSTERED 
([CustGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroups] ADD CONSTRAINT [DF_CustomerGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupUser' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupUser]
GO
CREATE TABLE [sal].[CustomerGroupUser](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserLevelID] [tinyint] NOT NULL default (0),
	[UserID] [int] NOT NULL default (0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupUser] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [UserGroupID] ASC, [UserLevelID] ASC, [UserID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupUser] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupUser] ADD CONSTRAINT [DF_CustomerGroupUser_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupInvT' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupInvT]
GO
CREATE TABLE [sal].[CustomerGroupInvT](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupInvT] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [InvTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupInvT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupInvT] ADD CONSTRAINT [DF_CustomerGroupInvT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupCutT' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupCutT]
GO
CREATE TABLE [sal].[CustomerGroupCutT](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupCutT] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [CustTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupCutT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupCutT] ADD CONSTRAINT [DF_CustomerGroupCutT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupPayT' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupPayT]
GO
CREATE TABLE [sal].[CustomerGroupPayT](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupPayT] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [PayTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupPayT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupPayT] ADD CONSTRAINT [DF_CustomerGroupPayT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupProv' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupProv]
GO
CREATE TABLE [sal].[CustomerGroupProv](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupProv] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [ProvinceID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupProv] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupProv] ADD CONSTRAINT [DF_CustomerGroupProv_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupCity' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupCity]
GO
CREATE TABLE [sal].[CustomerGroupCity](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupCity] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [CityID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupCity] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupCity] ADD CONSTRAINT [DF_CustomerGroupCity_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupAmoG' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupAmoG]
GO
CREATE TABLE [sal].[CustomerGroupAmoG](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[AmountID] [gen].[AmountID] NOT NULL,
	[AmountMin] [money] NOT NULL default(0),
	[AmountMax] [money] NOT NULL default(0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupAmoG] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [AmountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupAmoG] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupAmoG] ADD CONSTRAINT [DF_CustomerGroupAmoG_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupCust]
GO
CREATE TABLE [sal].[CustomerGroupCust](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupCust] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [CustomerID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupCust] ADD CONSTRAINT [DF_CustomerGroupCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerTypes]
GO

CREATE TABLE [sal].[CustomerTypes](
	[CustTypeID] [sal].[CustTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerTypes] PRIMARY KEY CLUSTERED 
([CustTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.CustomerTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[CustomerTypes] ADD CONSTRAINT [DF_CustomerTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DocTypes]
GO

CREATE TABLE [sal].[DocTypes](
	[DocTypeID] [gen].[DocTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DocTypes] PRIMARY KEY CLUSTERED 
([DocTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DocTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DocTypes] ADD CONSTRAINT [DF_DocTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvTypes]
GO

CREATE TABLE [sal].[InvTypes](
	[InvTypeID] [gen].[InvTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvTypes] PRIMARY KEY CLUSTERED 
([InvTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.InvTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvTypes] ADD CONSTRAINT [DF_InvTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accEntriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accEntriesDetail]'))
	DROP INDEX [IX_accEntriesDetail_ID_PERIOD_COLUMNS] ON [his].[accEntriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EntriesDetail' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[EntriesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[EntriesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accEntriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accEntriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EntriesDetail' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[EntriesDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accEntries_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accEntries]'))
	DROP INDEX [IX_accEntries_ID_PERIOD_COLUMNS] ON [his].[accEntries]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Entries' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[Entries] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[Entries]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accEntries' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accEntries]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Entries' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[Entries]
GO

CREATE TABLE [acc].[Entries](
	[EntryID] [acc].[EntryID] IDENTITY(1,1) NOT NULL,
	[EntDate] [smalldatetime] NOT NULL,
	[SubDiaID] [acc].[SubDiaID] NOT NULL,
	[EntDesc] [varchar](100) NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.Entries] PRIMARY KEY CLUSTERED 
	([EntryID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.Entries] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[Entries] ADD CONSTRAINT [DF_Entries_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[Entries]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[Entries]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accEntries))   
GO

CREATE NONCLUSTERED INDEX IX_accEntries_ID_PERIOD_COLUMNS   
   ON his.accEntries (ValidFrom, ValidTo, EntryID);   
GO


CREATE TABLE [acc].[EntriesDetail](
	[EntryID] [acc].[EntryID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[IsDebit] [bit] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.EntriesDetail] PRIMARY KEY CLUSTERED 
	([EntryID] ASC, [AccountID] ASC, [IsDebit] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.EntriesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[EntriesDetail] ADD CONSTRAINT [DF_EntriesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[EntriesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[EntriesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accEntriesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_accEntriesDetail_ID_PERIOD_COLUMNS   
   ON his.accEntriesDetail (ValidFrom, ValidTo, EntryID, AccountID, IsDebit);   
GO



IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accParIngBrutos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accParIngBrutos]'))
	DROP INDEX [IX_accParIngBrutos_ID_PERIOD_COLUMNS] ON [his].[accParIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParIngBrutos' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[ParIngBrutos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[ParIngBrutos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accParIngBrutos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accParIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParIngBrutos' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[ParIngBrutos]
GO

CREATE TABLE [acc].[ParIngBrutos](
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[AccVtaID] [acc].[AccountID] NOT NULL,
	[TaxPerID] [acc].[TaxID] NOT NULL,
	[TaxRetID] [acc].[TaxID] NOT NULL,
	[AgentPer] [bit] NOT NULL DEFAULT(0),
	[AgentRet] [bit] NOT NULL DEFAULT(0),
	[ExentPer] [bit] NOT NULL DEFAULT(0),
	[ExentRet] [bit] NOT NULL DEFAULT(0),
	[Tasa1Per] [money] NOT NULL DEFAULT(0),
	[IMin1Per] [money] NOT NULL DEFAULT(0),
	[Tasa2Per] [money] NOT NULL DEFAULT(0),
	[IMin2Per] [money] NOT NULL DEFAULT(0),
	[Tasa1Ret] [money] NOT NULL DEFAULT(0),
	[IMin1Ret] [money] NOT NULL DEFAULT(0),
	[Tasa2Ret] [money] NOT NULL DEFAULT(0),
	[IMin2Ret] [money] NOT NULL DEFAULT(0),
	[Adelanto] [bit] NOT NULL DEFAULT(0),
	[TasaAdel] [money] NOT NULL DEFAULT(0),
	[CoefAdel] [money] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.ParIngBrutos] PRIMARY KEY CLUSTERED 
([ProvinceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.ParIngBrutos] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [acc].[ParIngBrutos] ADD  CONSTRAINT [DF_ParIngBrutos_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[ParIngBrutos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[ParIngBrutos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accParIngBrutos))   
GO

CREATE NONCLUSTERED INDEX IX_accParIngBrutos_ID_PERIOD_COLUMNS   
   ON his.accParIngBrutos (ValidFrom, ValidTo, ProvinceID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accPercepcionesIBCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accPercepcionesIBCust]'))
	DROP INDEX [IX_accPercepcionesIBCust_ID_PERIOD_COLUMNS] ON [his].[accPercepcionesIBCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PercepcionesIBCust' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[PercepcionesIBCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[PercepcionesIBCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accPercepcionesIBCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accPercepcionesIBCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PercepcionesIBCust' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[PercepcionesIBCust]
GO

CREATE TABLE [acc].[PercepcionesIBCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.PercepcionesIBCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.PercepcionesIBCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[PercepcionesIBCust] ADD CONSTRAINT [DF_PercepcionesIBCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[PercepcionesIBCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[PercepcionesIBCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accPercepcionesIBCust))   
GO

CREATE NONCLUSTERED INDEX IX_accPercepcionesIBCust_ID_PERIOD_COLUMNS   
   ON his.accPercepcionesIBCust (ValidFrom, ValidTo, CustomerID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accRetencionesIBSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accRetencionesIBSupp]'))
	DROP INDEX [IX_accRetencionesIBSupp_ID_PERIOD_COLUMNS] ON [his].[accRetencionesIBSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetencionesIBSupp' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[RetencionesIBSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[RetencionesIBSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accRetencionesIBSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accRetencionesIBSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetencionesIBSupp' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[RetencionesIBSupp]
GO

CREATE TABLE [acc].[RetencionesIBSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL DEFAULT(0),
	[Coeficiente] [smallmoney] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.RetencionesIBSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.RetencionesIBSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[RetencionesIBSupp] ADD CONSTRAINT [DF_RetencionesIBSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[RetencionesIBSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[RetencionesIBSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetencionesIBSupp))   
GO

CREATE NONCLUSTERED INDEX IX_accRetencionesIBSupp_ID_PERIOD_COLUMNS   
   ON his.accRetencionesIBSupp (ValidFrom, ValidTo, SupplierID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesBank_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesBank]'))
	DROP INDEX [IX_accTaxesBank_ID_PERIOD_COLUMNS] ON [his].[accTaxesBank]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesBank' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesBank] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesBank]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesBank' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesBank]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesBank' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesBank]
GO

CREATE TABLE [acc].[TaxesBank](
	[BankID] [fin].[BankID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesBank] PRIMARY KEY CLUSTERED 
	([BankID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesBank] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesBank] ADD CONSTRAINT [DF_TaxesBank_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesBank]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesBank]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesBank))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesBank_ID_PERIOD_COLUMNS   
   ON his.accTaxesBank (ValidFrom, ValidTo, BankID, TaxID);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesCust]'))
	DROP INDEX [IX_accTaxesCust_ID_PERIOD_COLUMNS] ON [his].[accTaxesCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesCust' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesCust' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesCust]
GO

CREATE TABLE [acc].[TaxesCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesCust] ADD CONSTRAINT [DF_TaxesCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesCust))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesCust_ID_PERIOD_COLUMNS   
   ON his.accTaxesCust (ValidFrom, ValidTo, CustomerID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesSupp]'))
	DROP INDEX [IX_accTaxesSupp_ID_PERIOD_COLUMNS] ON [his].[accTaxesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesSupp' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesSupp' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesSupp]
GO

CREATE TABLE [acc].[TaxesSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesSupp] ADD CONSTRAINT [DF_TaxesSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesSupp))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesSupp_ID_PERIOD_COLUMNS   
   ON his.accTaxesSupp (ValidFrom, ValidTo, SupplierID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxBook]'))
	DROP INDEX [IX_accTaxBook_ID_PERIOD_COLUMNS] ON [his].[accTaxBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxBook' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxBook' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxBook]
GO

CREATE TABLE [acc].[TaxBook](
	[DocID] [gen].[DocID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,
	[AmountTax] [gen].[Amount] NOT NULL,
	[Coeficiente] [smallmoney] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxBook] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TaxID] ASC, [Tasa] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxBook] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxBook] ADD CONSTRAINT [DF_TaxBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxBook))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxBook_ID_PERIOD_COLUMNS   
   ON his.accTaxBook (ValidFrom, ValidTo, DocID, TaxID, Tasa);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankBook]'))
	DROP INDEX [IX_finBankBook_ID_PERIOD_COLUMNS] ON [his].[finBankBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBook' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [fin].[BankBook]
GO

CREATE TABLE [fin].[BankBook](
	[DocID] [gen].[DocID] NOT NULL,
	[TypeID] [tinyint] NOT NULL,
	[TBankID] [fin].[TBankID] NOT NULL,
	[IsDebit] [bit] NOT NULL,
	[BankDate] [date] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.BankBook] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TypeID] ASC, [TBankID] ASC, [IsDebit] ASC, [BankDate] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.BankBook] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankBook] ADD CONSTRAINT [DF_BankBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankBook))   
GO

CREATE NONCLUSTERED INDEX IX_finBankBook_ID_PERIOD_COLUMNS   
   ON his.finBankBook (ValidFrom, ValidTo, DocID, TypeID, TBankID, IsDebit, BankDate);   
GO



IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckPBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckPBook]'))
	DROP INDEX [IX_finCheckPBook_ID_PERIOD_COLUMNS] ON [his].[finCheckPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckPBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckPBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckPBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckPBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckPBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckPBook]
GO

CREATE TABLE [fin].[CheckPBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NOT NULL,
	[BankDate] [date] NULL,
	[Hsa] [tinyint] NOT NULL default(0),
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckPBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckPBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_Finances.CheckPBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CheckNum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CheckPBook] ADD CONSTRAINT [DF_CheckPBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckPBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckPBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckPBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckPBook_ID_PERIOD_COLUMNS   
   ON his.finCheckPBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckTBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckTBook]'))
	DROP INDEX [IX_finCheckTBook_ID_PERIOD_COLUMNS] ON [his].[finCheckTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckTBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckTBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckTBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckTBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckTBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckTBook]
GO

CREATE TABLE [fin].[CheckTBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[CurrencyID] [fin].[CurrencyID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NOT NULL,
	[BankDate] [date] NULL,
	[Hsa] [tinyint] NOT NULL default(0),
	[Amount] [money] NOT NULL,
	[DocI] [gen].[DocAccount] NOT NULL,
	[DocIDI] [gen].[DocID] NOT NULL,
	[DocO] [gen].[DocAccount] NOT NULL,
	[DocIDO] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckTBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckTBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UX_Finances.CheckTBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CityID] ASC,[CheckNum] ASC,[CurrencyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[CheckTBook] ADD CONSTRAINT [DF_CheckTBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckTBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckTBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckTBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckTBook_ID_PERIOD_COLUMNS   
   ON his.finCheckTBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finChecksBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finChecksBook]'))
	DROP INDEX [IX_finChecksBook_ID_PERIOD_COLUMNS] ON [his].[finChecksBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ChecksBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[ChecksBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[ChecksBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finChecksBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finChecksBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ChecksBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[ChecksBook]
GO

CREATE TABLE [fin].[ChecksBook](
	[CheckID] [fin].[CheckID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[CheckNumI] [fin].[CheckNum] NOT NULL,
	[CheckNumE] [fin].[CheckNum] NOT NULL,
	[CheckNumC] [fin].[CheckNum] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.ChecksBook] PRIMARY KEY CLUSTERED 
([CheckID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.ChecksBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[ChecksBook] ADD CONSTRAINT [DF_ChecksBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[ChecksBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[ChecksBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finChecksBook))   
GO

CREATE NONCLUSTERED INDEX IX_finChecksBook_ID_PERIOD_COLUMNS   
   ON his.finChecksBook (ValidFrom, ValidTo, CheckID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finDeposits_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finDeposits]'))
	DROP INDEX [IX_finDeposits_ID_PERIOD_COLUMNS] ON [his].[finDeposits]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Deposits' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[Deposits] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[Deposits]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finDeposits' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finDeposits]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Deposits' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Deposits]
GO

CREATE TABLE [fin].[Deposits](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('DP'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.Deposits] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.DepositsDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.Deposits] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[Deposits] ADD CONSTRAINT [DF_Deposits_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[Deposits]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[Deposits]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finDeposits))   
GO

CREATE NONCLUSTERED INDEX IX_finDeposits_ID_PERIOD_COLUMNS   
   ON his.finDeposits (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarEDetail]'))
	DROP INDEX [IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarEDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarEDetail' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarEDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarEDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarEDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarEDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarEDetail' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarEDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarE_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarE]'))
	DROP INDEX [IX_finPaymentsVarE_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarE]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarE' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarE] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarE]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarE' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarE]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarE' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarE]
GO

CREATE TABLE [fin].[PaymentsVarE](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('PV'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarE] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarEDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarE] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarE] ADD CONSTRAINT [DF_PaymentsVarE_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarE]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarE]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarE))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarE_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarE (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [fin].[PaymentsVarEDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarEDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [AccountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarEDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarEDetail] ADD CONSTRAINT [DF_PaymentsVarEDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarEDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarEDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarEDetail))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarEDetail (ValidFrom, ValidTo, DocID, AccountID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarIDetail]'))
	DROP INDEX [IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarIDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarIDetail' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarIDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarIDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarIDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarIDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarIDetail' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarIDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarI_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarI]'))
	DROP INDEX [IX_finPaymentsVarI_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarI]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarI' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarI] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarI]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarI' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarI]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarI' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarI]
GO

CREATE TABLE [fin].[PaymentsVarI](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('IV'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarI] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarIDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarI] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarI] ADD CONSTRAINT [DF_PaymentsVarI_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarI]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarI]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarI))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarI_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarI (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [fin].[PaymentsVarIDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarIDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [AccountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarIDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarIDetail] ADD CONSTRAINT [DF_PaymentsVarIDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarIDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarIDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarIDetail))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarIDetail (ValidFrom, ValidTo, DocID, AccountID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankTransfers]'))
	DROP INDEX [IX_finBankTransfers_ID_PERIOD_COLUMNS] ON [his].[finBankTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankTransfers' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankTransfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankTransfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankTransfers' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankTransfers]
GO

CREATE TABLE [fin].[BankTransfers](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('TB'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankTransfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankTransfersDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankTransfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankTransfers] ADD CONSTRAINT [DF_BankTransfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankTransfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankTransfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_finBankTransfers_ID_PERIOD_COLUMNS   
   ON his.finBankTransfers (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCashTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCashTransfers]'))
	DROP INDEX [IX_finCashTransfers_ID_PERIOD_COLUMNS] ON [his].[finCashTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashTransfers' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CashTransfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CashTransfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCashTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCashTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashTransfers' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CashTransfers]
GO

CREATE TABLE [fin].[CashTransfers](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('TC'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CashID] [fin].[CashID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CashTransfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashTransfersDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashTransfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[CashTransfers] ADD CONSTRAINT [DF_CashTransfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CashTransfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CashTransfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_finCashTransfers_ID_PERIOD_COLUMNS   
   ON his.finCashTransfers (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCashBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCashBook]'))
	DROP INDEX [IX_finCashBook_ID_PERIOD_COLUMNS] ON [his].[finCashBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CashBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CashBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCashBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCashBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CashBook]
GO

CREATE TABLE [fin].[CashBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[CashID] [fin].[CashID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CashBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CashBook] ADD CONSTRAINT [DF_CashBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CashBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CashBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCashBook_ID_PERIOD_COLUMNS   
   ON his.finCashBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransPBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransPBook]'))
	DROP INDEX [IX_finTransPBook_ID_PERIOD_COLUMNS] ON [his].[finTransPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransPBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransPBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransPBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransPBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransPBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransPBook]
GO

CREATE TABLE [fin].[TransPBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransPBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransPBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransPBook] ADD CONSTRAINT [DF_TransPBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransPBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransPBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransPBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransPBook_ID_PERIOD_COLUMNS   
   ON his.finTransPBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransTBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransTBook]'))
	DROP INDEX [IX_finTransTBook_ID_PERIOD_COLUMNS] ON [his].[finTransTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransTBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransTBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransTBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransTBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransTBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransTBook]
GO

CREATE TABLE [fin].[TransTBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocI] [gen].[DocAccount] NOT NULL,
	[DocIDI] [gen].[DocID] NOT NULL,
	[DocO] [gen].[DocAccount] NOT NULL,
	[DocIDO] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransTBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransTBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransTBook] ADD CONSTRAINT [DF_TransTBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransTBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransTBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransTBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransTBook_ID_PERIOD_COLUMNS   
   ON his.finTransTBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransFBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransFBook]'))
	DROP INDEX [IX_finTransFBook_ID_PERIOD_COLUMNS] ON [his].[finTransFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransFBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransFBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransFBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransFBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransFBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransFBook]
GO

CREATE TABLE [fin].[TransFBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransFBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransFBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransFBook] ADD CONSTRAINT [DF_TransFBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransFBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransFBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransFBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransFBook_ID_PERIOD_COLUMNS   
   ON his.finTransFBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankStatements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankStatements]'))
	DROP INDEX [IX_finBankStatements_ID_PERIOD_COLUMNS] ON [his].[finBankStatements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankStatements' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankStatements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankStatements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankStatements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankStatements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankStatements' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankStatements]
GO

CREATE TABLE [fin].[BankStatements](
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[AmountSRB] [gen].[Amount] NOT NULL,
	[AmountSIB] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankStatements] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankStatements] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankStatements] ADD CONSTRAINT [DF_BankStatements_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankStatements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankStatements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankStatements))   
GO

CREATE NONCLUSTERED INDEX IX_finBankStatements_ID_PERIOD_COLUMNS   
   ON his.finBankStatements (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAccounts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAccounts]'))
	DROP INDEX [IX_purAccounts_ID_PERIOD_COLUMNS] ON [his].[purAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Accounts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Accounts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAccounts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Accounts]
GO

CREATE TABLE [pur].[Accounts](
	[DocID] [gen].[DocID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AmountDoc] [gen].[Amount] NOT NULL,
	[AmountPay] [gen].[Amount] NOT NULL,
	[AmountPan] [gen].[Amount] NOT NULL,
	[State] [gen].[State],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Accounts] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Accounts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Accounts] ADD CONSTRAINT [DF_Accountsj_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Accounts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Accounts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccounts))   
GO

CREATE NONCLUSTERED INDEX IX_purAccounts_ID_PERIOD_COLUMNS   
   ON his.purAccounts (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAccRel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAccRel]'))
	DROP INDEX [IX_purAccRel_ID_PERIOD_COLUMNS] ON [his].[purAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AccRel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AccRel]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAccRel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AccRel]
GO

CREATE TABLE [pur].[AccRel](
	[DocID] [gen].[DocID] NOT NULL,
	[DocIDD] [gen].[DocID] NOT NULL,
	[DocD] [gen].[DocAccount] NOT NULL,
	[DocIDC] [gen].[DocID] NOT NULL,
	[DocC] [gen].[DocAccount] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AccRel] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DocIDD] ASC, [DocIDC] Asc)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AccRel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AccRel] ADD CONSTRAINT [DF_AccRel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AccRel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AccRel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccRel))   
GO

CREATE NONCLUSTERED INDEX IX_purAccRel_ID_PERIOD_COLUMNS   
   ON his.purAccRel (ValidFrom, ValidTo, DocID, DocIDD, DocIDC);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAdjustmentsAcc_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAdjustmentsAcc]'))
	DROP INDEX [IX_purAdjustmentsAcc_ID_PERIOD_COLUMNS] ON [his].[purAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AdjustmentsAcc]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAdjustmentsAcc' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AdjustmentsAcc]
GO

CREATE TABLE [pur].[AdjustmentsAcc](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('AC'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AdjustmentsAcc] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdjustmentsAccDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdjustmentsAcc] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AdjustmentsAcc] ADD CONSTRAINT [DF_AdjustmentsAcc_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AdjustmentsAcc]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AdjustmentsAcc]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdjustmentsAcc))   
GO

CREATE NONCLUSTERED INDEX IX_purAdjustmentsAcc_ID_PERIOD_COLUMNS   
   ON his.purAdjustmentsAcc (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAdmDocSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAdmDocSupp]'))
	DROP INDEX [IX_purAdmDocSupp_ID_PERIOD_COLUMNS] ON [his].[purAdmDocSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AdmDocSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AdmDocSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAdmDocSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAdmDocSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AdmDocSupp]
GO

CREATE TABLE [pur].[AdmDocSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[ExpDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AdmDocSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdmDocSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AdmDocSupp] ADD CONSTRAINT [DF_AdmDocSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AdmDocSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AdmDocSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdmDocSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purAdmDocSupp_ID_PERIOD_COLUMNS   
   ON his.purAdmDocSupp (ValidFrom, ValidTo, SupplierID, AdmDocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypes]'))
	DROP INDEX [IX_purFacTypes_ID_PERIOD_COLUMNS] ON [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypes]
GO

CREATE TABLE [pur].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypes_ID_PERIOD_COLUMNS   
   ON his.purFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypeSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypeSupp]'))
	DROP INDEX [IX_purFacTypeSupp_ID_PERIOD_COLUMNS] ON [his].[purFacTypeSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypeSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypeSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypeSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypeSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypeSupp]
GO

CREATE TABLE [pur].[FacTypeSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypeSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [FacTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypeSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypeSupp] ADD CONSTRAINT [DF_FacTypeSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypeSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypeSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypeSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypeSupp_ID_PERIOD_COLUMNS   
   ON his.purFacTypeSupp (ValidFrom, ValidTo, SupplierID, FacTypeID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvDesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvDesDetail]'))
	DROP INDEX [IX_purInvDesDetail_ID_PERIOD_COLUMNS] ON [his].[purInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvDesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvDesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[InvDesDetail]
GO


CREATE TABLE [pur].[InvDesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Description] [varchar](200) NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[Price] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvDesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvDesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvDesDetail] ADD CONSTRAINT [DF_InvDesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[InvDesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvDesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvDesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purInvDesDetail_ID_PERIOD_COLUMNS   
   ON his.purInvDesDetail (ValidFrom, ValidTo, DocID, Item);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoices_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoices]'))
	DROP INDEX [IX_purInvoices_ID_PERIOD_COLUMNS] ON [his].[purInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Invoices] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Invoices]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoices' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Invoices]
GO

CREATE TABLE [pur].[Invoices](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FC'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[RegDate] [gen].[DocDate] NOT NULL,
	[FinDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,	
	[AmountNGra] [gen].[Amount] NOT NULL,	
	[AmountIva] [gen].[Amount] NOT NULL,	
	[IvaTasas] [int] NOT NULL,
	[AmountPIva] [gen].[Amount] NOT NULL,	
	[AmountPIBr] [gen].[Amount] NOT NULL,	
	[AmountPMun] [gen].[Amount] NOT NULL,	
	[AmountIInt] [gen].[Amount] NOT NULL,
	[AmountOTri] [gen].[Amount] NOT NULL,	
	[AmountIFac] [gen].[Amount] NOT NULL,		
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Invoices] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Invoices] ADD CONSTRAINT [DF_Invoices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Invoices]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Invoices]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoices))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoices_ID_PERIOD_COLUMNS   
   ON his.purInvoices (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purSuppliers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purSuppliers]'))
	DROP INDEX [IX_purSuppliers_ID_PERIOD_COLUMNS] ON [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Suppliers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Suppliers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purSuppliers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Suppliers]
GO

CREATE TABLE [pur].[Suppliers](
	[SupplierID] [pur].[SupplierID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active] NOT NULL,
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[BankAccount] [fin].[BankAccount] NOT NULL,	
	[CBU] [fin].[CBU] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[NoteInv] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Suppliers] PRIMARY KEY CLUSTERED 
([SupplierID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Suppliers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Suppliers] ADD CONSTRAINT [DF_Suppliers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Suppliers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Suppliers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purSuppliers))   
GO

CREATE NONCLUSTERED INDEX IX_purSuppliers_ID_PERIOD_COLUMNS   
   ON his.purSuppliers (ValidFrom, ValidTo, SupplierID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPayments_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPayments]'))
	DROP INDEX [IX_purPayments_ID_PERIOD_COLUMNS] ON [his].[purPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Payments] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Payments]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPayments' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Payments]
GO

CREATE TABLE [pur].[Payments](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('OP'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Payments] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Payments] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Payments] ADD CONSTRAINT [DF_Payments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Payments]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Payments]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPayments))   
GO

CREATE NONCLUSTERED INDEX IX_purPayments_ID_PERIOD_COLUMNS   
   ON his.purPayments (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAccounts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAccounts]'))
	DROP INDEX [IX_salAccounts_ID_PERIOD_COLUMNS] ON [his].[salAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Accounts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Accounts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAccounts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Accounts]
GO

CREATE TABLE [sal].[Accounts](
	[DocID] [gen].[DocID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AmountDoc] [gen].[Amount] NOT NULL,
	[AmountPay] [gen].[Amount] NOT NULL,
	[AmountPan] [gen].[Amount] NOT NULL,
	[State] [gen].[State],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Accounts] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Accounts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Accounts] ADD CONSTRAINT [DF_Accountsj_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Accounts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Accounts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccounts))   
GO

CREATE NONCLUSTERED INDEX IX_salAccounts_ID_PERIOD_COLUMNS   
   ON his.salAccounts (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAccRel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAccRel]'))
	DROP INDEX [IX_salAccRel_ID_PERIOD_COLUMNS] ON [his].[salAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AccRel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AccRel]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAccRel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccRel]
GO

CREATE TABLE [sal].[AccRel](
	[DocID] [gen].[DocID] NOT NULL,
	[DocIDD] [gen].[DocID] NOT NULL,
	[DocD] [gen].[DocAccount] NOT NULL,
	[DocIDC] [gen].[DocID] NOT NULL,
	[DocC] [gen].[DocAccount] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccRel] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DocIDD] ASC, [DocIDC] Asc)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccRel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccRel] ADD CONSTRAINT [DF_AccRel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AccRel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AccRel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccRel))   
GO

CREATE NONCLUSTERED INDEX IX_salAccRel_ID_PERIOD_COLUMNS   
   ON his.salAccRel (ValidFrom, ValidTo, DocID, DocIDD, DocIDC);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAdjustmentsAcc_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAdjustmentsAcc]'))
	DROP INDEX [IX_salAdjustmentsAcc_ID_PERIOD_COLUMNS] ON [his].[salAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AdjustmentsAcc]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAdjustmentsAcc' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AdjustmentsAcc]
GO

CREATE TABLE [sal].[AdjustmentsAcc](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('AV'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[customerid] [sal].[CustomerID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AdjustmentsAcc] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdjustmentsAccDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdjustmentsAcc] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AdjustmentsAcc] ADD CONSTRAINT [DF_AdjustmentsAcc_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AdjustmentsAcc]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AdjustmentsAcc]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdjustmentsAcc))   
GO

CREATE NONCLUSTERED INDEX IX_salAdjustmentsAcc_ID_PERIOD_COLUMNS   
   ON his.salAdjustmentsAcc (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAdmDocCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAdmDocCust]'))
	DROP INDEX [IX_salAdmDocCust_ID_PERIOD_COLUMNS] ON [his].[salAdmDocCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AdmDocCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AdmDocCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAdmDocCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAdmDocCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AdmDocCust]
GO

CREATE TABLE [sal].[AdmDocCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[ExpDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AdmDocCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdmDocCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AdmDocCust] ADD CONSTRAINT [DF_AdmDocCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AdmDocCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AdmDocCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdmDocCust))   
GO

CREATE NONCLUSTERED INDEX IX_salAdmDocCust_ID_PERIOD_COLUMNS   
   ON his.salAdmDocCust (ValidFrom, ValidTo, CustomerID, AdmDocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salCustomers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salCustomers]'))
	DROP INDEX [IX_salCustomers_ID_PERIOD_COLUMNS] ON [his].[salCustomers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Customers' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Customers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Customers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salCustomers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salCustomers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Customers' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Customers]
GO

CREATE TABLE [sal].[Customers](
	[CustomerID] [sal].[CustomerID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active],
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[LimCredCtr] [bit] NOT NULL Default(0),
	[LimCredInv] [money] NOT NULL Default(0),
	[LimCredVal] [money] NOT NULL Default(0),
	[LimCredDay] [int] NOT NULL Default(0),
	[NoteInv] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Customers] PRIMARY KEY CLUSTERED 
([CustomerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Customers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Customers] ADD CONSTRAINT [DF_Customers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Customers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Customers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salCustomers))   
GO

CREATE NONCLUSTERED INDEX IX_salCustomers_ID_PERIOD_COLUMNS   
   ON his.salCustomers (ValidFrom, ValidTo, CustomerID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypeCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypeCust]'))
	DROP INDEX [IX_salFacTypeCust_ID_PERIOD_COLUMNS] ON [his].[salFacTypeCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypeCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypeCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypeCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypeCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypeCust]
GO

CREATE TABLE [sal].[FacTypeCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypeCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [FacTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypeCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypeCust] ADD CONSTRAINT [DF_FacTypeCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypeCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypeCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypeCust))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypeCust_ID_PERIOD_COLUMNS   
   ON his.salFacTypeCust (ValidFrom, ValidTo, CustomerID, FacTypeID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypes]'))
	DROP INDEX [IX_salFacTypes_ID_PERIOD_COLUMNS] ON [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypes]
GO

CREATE TABLE [sal].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypes_ID_PERIOD_COLUMNS   
   ON his.salFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvDesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvDesDetail]'))
	DROP INDEX [IX_salInvDesDetail_ID_PERIOD_COLUMNS] ON [his].[salInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[InvDesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvDesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvDesDetail]
GO

CREATE TABLE [sal].[InvDesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Description] [varchar](200) NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[Price] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvDesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvDesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvDesDetail] ADD CONSTRAINT [DF_InvDesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[InvDesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[InvDesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salInvDesDetail_ID_PERIOD_COLUMNS   
   ON his.salInvDesDetail (ValidFrom, ValidTo, DocID, Item);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvoices_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvoices]'))
	DROP INDEX [IX_salInvoices_ID_PERIOD_COLUMNS] ON [his].[salInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Invoices] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Invoices]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvoices' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Invoices]
GO

CREATE TABLE [sal].[Invoices](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FV'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[FinDate] [gen].[DocDate] NOT NULL,
	[Concepto] [tinyint] NULL,	
	[PerSerIni] [gen].[DocDate] NULL,
	[PerSerEnd] [gen].[DocDate] NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,	
	[AmountNGra] [gen].[Amount] NOT NULL,	
	[AmountIva] [gen].[Amount] NOT NULL,	
	[IvaTasas] [int] NOT NULL,
	[AmountPIva] [gen].[Amount] NOT NULL,	
	[AmountPIBr] [gen].[Amount] NOT NULL,	
	[AmountPMun] [gen].[Amount] NOT NULL,	
	[AmountIInt] [gen].[Amount] NOT NULL,
	[AmountOTri] [gen].[Amount] NOT NULL,	
	[AmountIFac] [gen].[Amount] NOT NULL,		
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Copies] [tinyint] NOT NULL DEFAULT(0),
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvoicesDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Invoices] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Invoices] ADD CONSTRAINT [DF_Invoices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Invoices]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Invoices]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoices))   
GO

CREATE NONCLUSTERED INDEX IX_salInvoices_ID_PERIOD_COLUMNS   
   ON his.salInvoices (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPayments_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPayments]'))
	DROP INDEX [IX_salPayments_ID_PERIOD_COLUMNS] ON [his].[salPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Payments] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Payments]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPayments' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Payments]
GO

CREATE TABLE [sal].[Payments](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('RE'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Payments] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Payments] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Payments] ADD CONSTRAINT [DF_Payments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Payments]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Payments]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPayments))   
GO

CREATE NONCLUSTERED INDEX IX_salPayments_ID_PERIOD_COLUMNS   
   ON his.salPayments (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_genCities_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[genCities]'))
	DROP INDEX [IX_genCities_ID_PERIOD_COLUMNS] ON [his].[genCities]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cities' AND TABLE_SCHEMA = 'gen')
	BEGIN
		ALTER TABLE [gen].[Cities] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [gen].[Cities]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'genCities' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[genCities]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cities' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Cities]
GO

CREATE TABLE [gen].[Cities](
	[CityID] [gen].[CityID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Cities] PRIMARY KEY CLUSTERED 
(	[CityID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Cities] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Cities] ADD  CONSTRAINT [DF_Cities_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [gen].[Cities]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [gen].[Cities]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.genCities))   
GO

CREATE NONCLUSTERED INDEX IX_genCities_ID_PERIOD_COLUMNS   
   ON his.genCities (ValidFrom, ValidTo, CityID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_qmsComplaints_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[qmsComplaints]'))
	DROP INDEX [IX_qmsComplaints_ID_PERIOD_COLUMNS] ON [his].[qmsComplaints]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Complaints' AND TABLE_SCHEMA = 'qms')
	BEGIN
		ALTER TABLE [qms].[Complaints] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [qms].[Complaints]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'qmsComplaints' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[qmsComplaints]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Complaints' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[Complaints]
GO

CREATE TABLE [qms].[Complaints](
	[DocID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Severity] [gen].[Severity] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.Complaints] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.Complaints] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[Complaints] ADD CONSTRAINT [DF_Complaints_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [qms].[Complaints]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [qms].[Complaints]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsComplaints))   
GO

CREATE NONCLUSTERED INDEX IX_qmsComplaints_ID_PERIOD_COLUMNS   
   ON his.qmsComplaints (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_qmsDetours_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[qmsDetours]'))
	DROP INDEX [IX_qmsDetours_ID_PERIOD_COLUMNS] ON [his].[qmsDetours]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Detours' AND TABLE_SCHEMA = 'qms')
	BEGIN
		ALTER TABLE [qms].[Detours] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [qms].[Detours]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'qmsDetours' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[qmsDetours]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Detours' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[Detours]
GO

CREATE TABLE [qms].[Detours](
	[DocID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Severity] [gen].[Severity] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Detours] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Detours] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[Detours] ADD CONSTRAINT [DF_Detours_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [qms].[Detours]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [qms].[Detours]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsDetours))   
GO

CREATE NONCLUSTERED INDEX IX_qmsDetours_ID_PERIOD_COLUMNS   
   ON his.qmsDetours (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_qmsTickets_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[qmsTickets]'))
	DROP INDEX [IX_qmsTickets_ID_PERIOD_COLUMNS] ON [his].[qmsTickets]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Tickets' AND TABLE_SCHEMA = 'qms')
	BEGIN
		ALTER TABLE [qms].[Tickets] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [qms].[Tickets]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'qmsTickets' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[qmsTickets]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Tickets' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[Tickets]
GO

CREATE TABLE [qms].[Tickets](
	[DocID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Severity] [gen].[Severity] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.Tickets] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.Tickets] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[Tickets] ADD CONSTRAINT [DF_Tickets_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [qms].[Tickets]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [qms].[Tickets]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsTickets))   
GO

CREATE NONCLUSTERED INDEX IX_qmsTickets_ID_PERIOD_COLUMNS   
   ON his.qmsTickets (ValidFrom, ValidTo, DocID);   
GO

--Controla que un Documento solo pueda tener asignado un Asiento Activo
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[acc].[CK_acc.Entries_DocID]') 
	AND parent_object_id = OBJECT_ID(N'[acc].[Entries]'))
	ALTER TABLE [acc].[Entries] DROP CONSTRAINT [CK_acc.Entries_DocID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnChkEntriesDocID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [acc].[ufnChkEntriesDocID]
GO

Create Function [acc].[ufnChkEntriesDocID]
	(@DocID int,@StdID char(1),@EntryID int)
Returns Int
AS
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 DocID From [acc].[Entries]
		Where DocID=@DocID and StdID=' ' and EntryID<>@EntryID
			and @StdID=' ')
	If @RetVal is null Set @RetVal=99999999
	Return (@RetVal)
End
GO
Alter Table [acc].[Entries]
	With NoCheck Add Constraint [CK_acc.Entries_DocID]
	Check ([DocID]=0 Or [DocID]<>[acc].[ufnChkEntriesDocID]([DocID],[StdID],[EntryID]))
GO
ALTER TABLE [acc].[Entries] CHECK CONSTRAINT [CK_acc.Entries_DocID]
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[acc].[fuEntries]'))
	Drop Trigger [acc].[fuEntries]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[acc].[fdEntries]'))
	Drop Trigger [acc].[fdEntries]
GO

Create Trigger [acc].[fuEntries] On [acc].[Entries] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)		
			Delete From [acc].[EntriesDetail] Where EntryID In
				(Select i.EntryID From Inserted i
					Left Outer Join Deleted d On i.EntryID=d.EntryID
					Where i.StdID='A' and d.StdID<>'A')
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [acc].[fdEntries] On [acc].[Entries] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [acc].[EntriesDetail] Where EntryID In
			(Select EntryID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdCauseDocs_dboStdCauses_Cascade')
	ALTER TABLE [dbo].[StdCauseDocs] DROP CONSTRAINT [FK_dboStdCauseDocs_dboStdCauses_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdCauseDocs_dboAppDocs_Cascade')
	ALTER TABLE [dbo].[StdCauseDocs] DROP CONSTRAINT [FK_dboStdCauseDocs_dboAppDocs_Cascade]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauses' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdCauseDocs]
		   ADD CONSTRAINT FK_dboStdCauseDocs_dboStdCauses_Cascade
		   FOREIGN KEY (StdCauseID) REFERENCES [dbo].[StdCauses](StdCauseID) ON DELETE CASCADE
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdCauseDocs]
		   ADD CONSTRAINT FK_dboStdCauseDocs_dboAppDocs_Cascade
		   FOREIGN KEY (DocTyp) REFERENCES [dbo].[AppDocs](DocTyp) ON DELETE CASCADE
	END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdWFlows_dboAppDocs_Cascade')
	ALTER TABLE [dbo].[StdWFlows] DROP CONSTRAINT [FK_dboStdWFlows_dboAppDocs_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdWFlows' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdWFlows]
		   ADD CONSTRAINT FK_dboStdWFlows_dboAppDocs_Cascade
		   FOREIGN KEY (DocTyp) REFERENCES [dbo].[StdWFlows](DocTyp) ON DELETE CASCADE
	END
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idAccountManagement]'))
	Drop Trigger [pur].[idAccountManagement]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAccountManagementDocs]'))
	Drop Trigger [pur].[fiAccountManagementDocs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAccountManagementDocs]'))
	Drop Trigger [pur].[fdAccountManagementDocs]
GO

Create Trigger [pur].[idAccountManagement] On [pur].[AccountManagement] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[AccountManagementDocs] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fiAccountManagementDocs] On [pur].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set State=y.State
			From [pur].[Accounts] x,
			(Select a.DocID,b.State From Inserted a
				Left Outer Join [pur].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdAccountManagementDocs] On [pur].[AccountManagementDocs] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
			From [pur].[Accounts] x,
			(Select a.DocID,b.State From Deleted a
				Left Outer Join [pur].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAccounts]'))
	Drop Trigger [pur].[fuAccounts]
GO

Create Trigger [pur].[fuAccounts] On [pur].[Accounts] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(AmountDoc) OR Update(AmountPay) OR Update(AmountPan)
			Begin
				Update [pur].[Accounts]
					Set State=y.State
					From [pur].[Accounts] x,
					(Select DocID,State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
						From Inserted) y
					Where x.DocID=y.DocID	
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAccRel]'))
	Drop Trigger [pur].[fiAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAccRel]'))
	Drop Trigger [pur].[fdAccRel]
GO


Create Trigger [pur].[fiAccRel] On [pur].[AccRel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From inserted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From inserted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdAccRel] On [pur].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [pur].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Deleted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [pur].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Deleted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAdjustmentsAcc]'))
	Drop Trigger [pur].[fiAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAdjustmentsAcc]'))
	Drop Trigger [pur].[fdAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAdjustmentsAcc]'))
	Drop Trigger [pur].[fuAdjustmentsAcc]
GO

Create Trigger [pur].[fiAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,supplierid,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,docdate,supplierid,amount	
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDC In 
			(Select docid From Deleted)				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(DocDate)			
			Begin
				Update [gen].[Documents]
					Set Doc='AC'+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.DocDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID														
			End
		If Update(InvTypeID) or Update(SupplierID)
			Begin
				Update [pur].[Accounts]
					Set InvTypeID=i.InvTypeID,SupplierID=i.SupplierID
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdFacTypes]'))
	Drop Trigger [pur].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuFacTypes]'))
	Drop Trigger [pur].[fuFacTypes]
GO

Create Trigger [pur].[fuFacTypes] On [pur].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [pur].[FacTypeSupp]
					Set Active=0
					From [pur].[FacTypeSupp]
					Where FacTypeID In
						(Select FacTypeID From Inserted Where Active=0)
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdFacTypes] On [pur].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where FacTypeID In 
			(Select FacTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvoices]'))
	Drop Trigger [pur].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvoices]'))
	Drop Trigger [pur].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuInvoices]'))
	Drop Trigger [pur].[fuInvoices]
GO

Create Trigger [pur].[fiInvoices] On [pur].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,SupplierID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,expdate,SuppPayID,amount	
				From Inserted Where StdID<>'A'				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvoices] On [pur].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuInvoices] On [pur].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(SupplierID)		
			OR Update(DocDate) OR Update(ExpDate) 
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.ExpDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+') '+i.SupplierName,
						EntDate=i.DocDate
					From [gen].[Documents] a,(Select a.DocID,a.Doc,a.DocLet,a.DocPto,a.DocNum,
						a.DocDate,a.SupplierID,SupplierName=isnull(b.Name,'') From Inserted a
						Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID) i
					Where a.DocID=i.DocID																	
			End
		If Update(InvTypeID) or Update(SuppPayID)
			Begin
				Update [pur].[Accounts]
					Set InvTypeID=i.InvTypeID,SupplierID=i.SuppPayID
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate OR d.UpdDate is Null
						Group By i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [pur].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDC In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [acc].[Entries]
						Set StdID='A'
						From [acc].[Entries]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
				End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvTypes]'))
	Drop Trigger [pur].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idInvTypes]'))
	Drop Trigger [pur].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvTypes]'))
	Drop Trigger [pur].[fiInvTypes]
GO

Create Trigger [pur].[fiInvTypes] On [pur].[InvTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[FacTypes]
			(Name,InvTypeID,Active,UpdUser,UpdDate)
			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[idInvTypes] On [pur].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [pur].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [pur].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Compras Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvTypes] On [pur].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypes] Where InvTypeID In 
			(Select InvTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSuppliers]'))
	Drop Trigger [pur].[fdSuppliers]
GO

Create Trigger [pur].[fdSuppliers] On [pur].[Suppliers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [pur].[AdmDocSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[RetencionesIBSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[TaxesSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idAccountManagement]'))
	Drop Trigger [sal].[idAccountManagement]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAccountManagementDocs]'))
	Drop Trigger [sal].[fiAccountManagementDocs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccountManagementDocs]'))
	Drop Trigger [sal].[fdAccountManagementDocs]
GO

Create Trigger [sal].[idAccountManagement] On [sal].[AccountManagement] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[AccountManagementDocs] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fiAccountManagementDocs] On [sal].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set State=y.State
			From [sal].[Accounts] x,
			(Select a.DocID,b.State From Inserted a
				Left Outer Join [sal].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAccountManagementDocs] On [sal].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
			From [sal].[Accounts] x,
			(Select a.DocID,b.State From Deleted a
				Left Outer Join [sal].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAccounts]'))
	Drop Trigger [sal].[fuAccounts]
GO

Create Trigger [sal].[fuAccounts] On [sal].[Accounts] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(AmountDoc) OR Update(AmountPay) OR Update(AmountPan)
			Begin
				Update [sal].[Accounts]
					Set State=y.State
					From [sal].[Accounts] x,
					(Select DocID,State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
						From Inserted) y
					Where x.DocID=y.DocID	
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAccRel]'))
	Drop Trigger [sal].[fiAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccRel]'))
	Drop Trigger [sal].[fdAccRel]
GO

Create Trigger [sal].[fiAccRel] On [sal].[AccRel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Inserted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Inserted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAccRel] On [sal].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [sal].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Deleted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [sal].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Deleted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAdjustmentsAcc]'))
	Drop Trigger [sal].[fiAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAdjustmentsAcc]'))
	Drop Trigger [sal].[fdAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAdjustmentsAcc]'))
	Drop Trigger [sal].[fuAdjustmentsAcc]
GO

Create Trigger [sal].[fiAdjustmentsAcc] On [sal].[AdjustmentsAcc] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,customerid,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,docdate,customerid,amount	
				From Inserted 				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAdjustmentsAcc] On [sal].[AdjustmentsAcc] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDC In 
			(Select docid From Deleted)				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuAdjustmentsAcc] On [sal].[AdjustmentsAcc] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(DocDate)			
			Begin
				Update [gen].[Documents]
					Set Doc='AV'+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [sal].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.DocDate
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [sal].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [sal].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID														
			End
		If Update(InvTypeID) or Update(CustomerID)
			Begin
				Update [sal].[Accounts]
					Set InvTypeID=i.InvTypeID,CustomerID=i.CustomerID
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomerGroups]'))
	Drop Trigger [sal].[fdCustomerGroups]
GO

Create Trigger [sal].[fdCustomerGroups] On [sal].[CustomerGroups] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[CustomerGroupUser] Where CustGroupID In 
			(Select CustGroupID From Deleted)
		Delete From [sal].[CustomerGroupCust] Where CustGroupID In 
			(Select CustGroupID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomers]'))
	Drop Trigger [sal].[fdCustomers]
GO


Create Trigger [sal].[fdCustomers] On [sal].[Customers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[AdmDocCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[PercepcionesIBCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[TaxesCust] Where CustomerID In 
			(Select CustomerID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdFacTypes]'))
	Drop Trigger [sal].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuFacTypes]'))
	Drop Trigger [sal].[fuFacTypes]
GO

Create Trigger [sal].[fuFacTypes] On [sal].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [sal].[FacTypeCust]
					Set Active=0
					From [sal].[FacTypeCust]
					Where FacTypeID In
						(Select FacTypeID From Inserted Where Active=0)
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdFacTypes] On [sal].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where FacTypeID In 
			(Select FacTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvoices]'))
	Drop Trigger [sal].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvoices]'))
	Drop Trigger [sal].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuInvoices]'))
	Drop Trigger [sal].[fuInvoices]
GO

Create Trigger [sal].[fiInvoices] On [sal].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,CustomerID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,expdate,CustPayID,amount	
				From Inserted Where StdID<>'A'					
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvoices] On [sal].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuInvoices] On [sal].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(CustomerID)		
			OR Update(DocDate) OR Update(ExpDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [sal].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.ExpDate
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [sal].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [sal].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+') '+i.CustomerName,
						EntDate=i.DocDate
					From [gen].[Documents] a,(Select a.DocID,a.Doc,a.DocLet,a.DocPto,a.DocNum,
						a.DocDate,a.CustomerID,CustomerName=isnull(b.Name,'') From Inserted a
						Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID) i
					Where a.DocID=i.DocID																	
			End
		If Update(InvTypeID) or Update(CustPayID)
			Begin
				Update [sal].[Accounts]
					Set InvTypeID=i.InvTypeID,CustomerID=i.CustPayID
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate OR d.UpdDate is Null
						Group By i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [sal].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sal].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sal].[AccRel] Where DocIDC In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [acc].[Entries]
						Set StdID='A'
						From [acc].[Entries]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
				End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvTypes]'))
	Drop Trigger [sal].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idInvTypes]'))
	Drop Trigger [sal].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvTypes]'))
	Drop Trigger [sal].[fiInvTypes]
GO

Create Trigger [sal].[fiInvTypes] On [sal].[InvTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[FacTypes]
			(Name,InvTypeID,Active,UpdUser,UpdDate)
			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[idInvTypes] On [sal].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [sal].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [sal].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Ventas Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvTypes] On [sal].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypes] Where InvTypeID In 
			(Select InvTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS(SELECT 1 from sys.views where name='vCities' and type='v')
	DROP VIEW [gen].[vCities]
GO

Create View [gen].[vCities]
As
Select a.CityID,a.Name,a.ProvinceID,ProvinceName=b.name,
	a.Active,a.Enabled,a.PostalCode,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
	From [gen].[Cities] a
	Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
GO

IF EXISTS(SELECT 1 from sys.views where name='vEntries' and type='v')
	DROP VIEW [acc].[vEntries]
GO

Create View [acc].[vEntries]
As
	Select a.EntryID,a.EntDesc,a.EntDate,a.DocID,a.Closed,
		a.SubDiaID,SubDiaName=isnull(b.Name,''),a.StdID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [acc].[Entries] a
		Left Outer Join [acc].[SubDialy] b On a.SubDiaID=b.SubDiaID
GO


IF EXISTS(SELECT 1 from sys.views where name='vIvaTasas' and type='v')
	DROP VIEW [acc].[vIvaTasas]
GO

Create View [acc].[vIvaTasas]
As
Select a.IvaTasaID,a.Name,a.Tasa,a.ActiveSal,a.ActivePur,a.IvaBookGral,
	a.IvaTypeID,IvaTypeName=b.Name,
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
	From [acc].[IvaTasas] a
	Left Outer Join [acc].[IvaTasaTypes] b On a.IvaTypeID=b.IvaTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vTaxBook' and type='v')
	DROP VIEW [acc].[vTaxBook]
GO

Create View [acc].[vTaxBook]
As
	Select b.TaxGroupID,TaxGroupName=f.Name,
		b.TaxTypeID,TaxTypeName=e.Name,
		a.TaxID,TaxName=isnull(b.Name,''),
		TaxDate=d.EntDate,Description=isnull(d.EntDesc,''),
		a.AmountGrav,a.AmountTax,a.Tasa,a.Coeficiente,
		b.AccountID,AccountName=isnull(c.Name,''),a.DocID
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Left Outer Join [acc].[Entries] d On a.DocID=d.DocID
		Left Outer Join [acc].[TaxTypes] e On b.TaxTypeID=e.TaxTypeID
		Left Outer Join [acc].[TaxGroups] f On b.TaxGroupID=f.TaxGroupID
GO

IF EXISTS(SELECT 1 from sys.views where name='vBankAccounts' and type='v')
	DROP VIEW [fin].[vBankAccounts]
GO

Create View [fin].[vBankAccounts]
As
	Select a.BankID,a.Name,a.Active,a.Enabled,a.Cbu,a.BankAccount,
		a.currencyid,currencyname=isnull(b.name,''),
		currency=isnull(b.currency,''),a.cityid,
		ProvinceID=isnull(d.ProvinceID,''),
		ProvinceName=isnull(d.ProvinceName,''),
		CityName=isnull(d.name,''),
		CityPostalCode=isnull(d.PostalCode,''),
		a.btypeid,btypename=isnull(c.name,''),a.hsa,a.ich,
		a.accountid,a.accpdebid,a.accpcreid,a.accptraid,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[BankAccounts] a
		Left Outer Join [fin].[Currencies] b On a.currencyid=b.currencyid
		Left Outer Join [fin].[BankAccountTypes] c On a.btypeid=c.btypeid
		Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
GO

IF EXISTS(SELECT 1 from sys.views where name='vCash' and type='v')
	DROP VIEW [fin].[vCash]
GO

Create View [fin].[vCash]
As
	Select a.CashID,a.Name,a.Active,a.Enabled,a.accountid,
		a.currencyid,currencyname=isnull(b.name,''),
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[Cash] a
		Left Outer Join [fin].[Currencies] b On a.currencyid=b.currencyid
GO

IF EXISTS(SELECT 1 from sys.views where name='vCheckPBook' and type='v')
	DROP VIEW [fin].[vCheckPBook]
GO

Create View [fin].[vCheckPBook]
As
	Select a.TBankID,a.bankid,bankname=isnull(b.name,''),
		a.CheckNum,a.checkdate,a.depodate,a.bankdate,
		b.currencyid,b.currency,checktype='P',b.cityID,
		City=b.provinceid+' '+b.cityname,
		AccountID=b.AccPDebID,AccountName=isnull(c.name,''),
		a.hsa,a.amount,a.doc,a.docid,a.stdid,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[CheckPBook] a
		Left Outer Join [fin].[vBankAccounts] b On a.bankid=b.bankid
		Left Outer Join [acc].[Accounts] c On b.AccPDebID=c.AccountID
GO

IF EXISTS(SELECT 1 from sys.views where name='vChecksBook' and type='v')
	DROP VIEW [fin].[vChecksBook]
GO

Create View [fin].[vChecksBook]
As
	Select a.checkid,a.bankid,bankname=isnull(b.name,''),
		a.CheckNumi,a.CheckNume,a.CheckNumc,a.active,a.enabled,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[ChecksBook] a
		Left Outer Join [fin].[BankAccounts] b On a.bankid=b.bankid
GO

IF EXISTS(SELECT 1 from sys.views where name='vCheckTBook' and type='v')
	DROP VIEW [fin].[vCheckTBook]
GO

Create View [fin].[vCheckTBook]
As
	Select a.TBankID,a.bankid,bankname=isnull(b.name,''),
		a.CheckNum,a.checkdate,a.depodate,a.bankdate,
		a.currencyid,d.currency,checktype='T',a.cityID,
		City=c.provinceid+' '+c.name,
		AccountID=d.AccountID,d.AccountName,
		a.hsa,a.amount,a.doci,a.docidi,a.doco,a.docido,a.stdid,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[CheckTBook] a
		Left Outer Join [fin].[Banks] b On a.bankid=b.bankid
		Left Outer Join [gen].[Cities] c On a.cityid=c.cityid
		Left Outer Join [fin].[vCurrencies] d On a.currencyid=d.currencyid
GO

IF EXISTS(SELECT 1 from sys.views where name='vCurrencies' and type='v')
	DROP VIEW [fin].[vCurrencies]
GO

Create View [fin].[vCurrencies]
As
	Select a.CurrencyID,a.Name,a.Currency,
		a.AccountID,AccountName=isnull(b.name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [fin].[Currencies] a
		Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
GO


IF EXISTS(SELECT 1 from sys.views where name='vProvinces' and type='v')
	DROP VIEW [gen].[vProvinces]
GO

Create View [gen].[vProvinces]
As
	Select a.ProvinceID,a.Name,a.RegionID,RegionName=isnull(b.name,''),
		a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [gen].[Provinces] a
		Left Outer Join [gen].[Regions] b On a.RegionID=b.RegionID
GO

IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsAcc' and type='v')
	DROP VIEW [pur].[vAdjustmentsAcc]
IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsAcc' and type='v')
	DROP VIEW [pur].[vDocAdjustmentsAcc]
GO

Create View [pur].[vAdjustmentsAcc]
As
	Select a.docid,a.doctyp,a.invtypeid,a.doclet,a.doc,a.docpto,a.docnum,a.docdate,
		a.supplierid,SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[AdjustmentsAcc] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocAdjustmentsAcc]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vAdjustmentsAcc] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vAdmDocTypes' and type='v')
	DROP VIEW [pur].[vAdmDocTypes]
GO

Create View [pur].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.SuppTypeID,SuppTypeName=c.Name,a.IsRequired
		From [pur].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [pur].[SupplierTypes] c On a.SuppTypeID=c.SuppTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocInvoices' and type='v')
	DROP VIEW [pur].[vDocInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [pur].[vInvoices]
GO

Create View [pur].[vInvoices]
As
	Select a.docid,a.doctyp,a.invtypeid,a.factypeid,
		a.doclet,a.doc,a.docpto,a.docnum,a.trans,
		a.docdate,a.expdate,a.regdate,a.findate,
		a.Supplierid,a.SuppPayid,a.paytypeid,
		SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		daysexp=case when a.docdate is not null and a.expdate is not null 
			then datediff(dd,a.docdate,a.expdate) else 0 end,
		daysfin=case when a.docdate is not null and a.findate is not null 
			then datediff(dd,a.docdate,a.findate) else 0 end,
		a.amount,a.amountgrav,a.amountngra,a.amountiva,a.ivatasas,
		a.amountpiva,a.amountpibr,a.amountpmun,a.amountiint,
		a.amountotri,a.amountifac,a.discount1,a.discount2,a.discfinc,
		a.cai,a.caiexp,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [pur].[Invoices] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocInvoices]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vInvoices] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vInvTypeSupp' and type='v')
	DROP VIEW [pur].[vInvTypeSupp]
GO

Create View [pur].[vInvTypeSupp]
As
	Select b.InvTypeID,a.SupplierID
		From [pur].[FacTypeSupp] a
		Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.SupplierID
GO

IF EXISTS(SELECT 1 from sys.views where name='vSuppliers' and type='v')
	DROP VIEW [pur].[vSuppliers]
GO

Create View [pur].[vSuppliers]
As
	Select a.supplierid,a.name,a.active,a.enabled,a.supptypeid,a.paytypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,a.gciatypeid,a.gciainsc,
		a.ingbtypeid,a.ingbinsc,a.accdeuid,a.accacrid,
		cai,caiexp,bankid,bankaccount,cbu,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,
		AccDeuName=isnull(c.Name,''),AccAcrName=isnull(d.Name,''),
		DaysExp,DaysFin,Discount1,Discount2,DiscFinc,
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,VacationsDateIni,VacationsDateEnd,a.NoteInv
		From [pur].[Suppliers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On a.AccDeuID=c.AccountID
		Left Outer Join [acc].[Accounts] d On a.AccAcrID=d.AccountID
GO

IF EXISTS(SELECT 1 from sys.views where name='vComplaintDocs' and type='v')
	DROP VIEW [qms].[vComplaintDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vComplaintDocs]
As
Select DocTyp,DocID,ComplaintID,Complaint From
(
	Select a.DocTyp,a.DocID,a.ComplaintID,Complaint=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.ComplaintID Desc) y
		From [qms].[ComplaintDocs] a
		Left Outer Join [qms].[Complaints] b On a.ComplaintID=b.DocID
) z
Where y=1
GO

IF EXISTS(SELECT 1 from sys.views where name='vDetourDocs' and type='v')
	DROP VIEW [qms].[vDetourDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vDetourDocs]
As
Select DocTyp,DocID,DetourID,Detour From
(
	Select a.DocTyp,a.DocID,a.DetourID,Detour=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.DetourID Desc) y
		From [qms].[DetourDocs] a
		Left Outer Join [qms].[Detours] b On a.DetourID=b.DocID
) z
Where y=1
GO

IF EXISTS(SELECT 1 from sys.views where name='vTicketDocs' and type='v')
	DROP VIEW [qms].[vTicketDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vTicketDocs]
As
Select DocTyp,DocID,TicketID,Ticket From
(
	Select a.DocTyp,a.DocID,a.TicketID,Ticket=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.TicketID Desc) y
		From [qms].[TicketDocs] a
		Left Outer Join [qms].[Tickets] b On a.TicketID=b.DocID
) z
Where y=1
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsAcc' and type='v')
	DROP VIEW [sal].[vDocAdjustmentsAcc]
IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsAcc' and type='v')
	DROP VIEW [sal].[vAdjustmentsAcc]
GO

Create View [sal].[vAdjustmentsAcc]
As
	Select a.docid,a.doctyp,a.invtypeid,a.doclet,a.doc,a.docpto,a.docnum,a.docdate,
		a.customerid,CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[AdjustmentsAcc] a
		Left Outer Join [sal].[Customers] b On a.customerid=b.customerid
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [sal].[vDocAdjustmentsAcc]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vAdjustmentsAcc] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vAdmDocTypes' and type='v')
	DROP VIEW [sal].[vAdmDocTypes]
GO

Create View [sal].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.CustTypeID,CustTypeName=c.Name,a.IsRequired
		From [sal].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [sal].[CustomerTypes] c On a.CustTypeID=c.CustTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vCustomers' and type='v')
	DROP VIEW [sal].[vCustomers]
GO

Create View [sal].[vCustomers]
As
	Select a.Customerid,a.name,a.active,a.enabled,a.CustTypeID,
		a.paytypeid,a.daysexp,a.daysfin,a.taxname,
		a.admdoc,a.cuit,a.ivaid,a.gciatypeid,a.gciainsc,
		a.ingbtypeid,a.ingbinsc,
		accdeuid=case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end,
		accacrid=case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] Where ProvinceID=b.ProvinceID) else a.AccAcrID end,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,
		a.discount1,a.discount2,a.discfinc,
		a.upduser,a.upddate,a.creuser,a.credate,
		AccDeuName=isnull(c.Name,''),AccAcrName=isnull(d.Name,''),
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,VacationsDateIni,VacationsDateEnd,
		a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end=c.AccountID
		Left Outer Join [acc].[Accounts] d On case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] 
			Where ProvinceID=b.ProvinceID) else a.AccAcrID end=d.AccountID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocInvoices' and type='v')
	DROP VIEW [sal].[vDocInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [sal].[vInvoices]
GO

Create View [sal].[vInvoices]
As
	Select a.docid,a.doctyp,a.invtypeid,a.factypeid,a.doctypeid,
		a.doclet,a.doc,a.docpto,a.docnum,a.trans,
		a.docdate,a.expdate,a.findate,a.concepto,a.perserini,a.perserend,
		daysexp=case when a.docdate is not null and a.expdate is not null 
			then datediff(dd,a.docdate,a.expdate) else 0 end,
		daysfin=case when a.docdate is not null and a.findate is not null 
			then datediff(dd,a.docdate,a.findate) else 0 end,
		a.customerid,a.custpayid,a.paytypeid,
		CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.amountgrav,a.amountngra,a.amountiva,a.ivatasas,
		a.amountpiva,a.amountpibr,a.amountpmun,a.amountiint,
		a.amountotri,a.amountifac,a.discount1,a.discount2,a.discfinc,
		a.cai,a.caiexp,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,
		a.note,a.noteheader,a.notefooter,a.copies,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed,
		b.cuit,ivaname=isnull(d.Name,''),paytypename=isnull(e.Name,''),
		postalcode=case when b.postalcode<>'' then b.postalcode
			else c.postalcode end,c.provincename,
		address=rtrim(b.addressstreet)+' '+rtrim(b.addressnumber)+
			case when b.addressfloor=0 then '' else +rtrim(b.addressfloor) end,
		z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
		z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [acc].[Iva] d On b.IvaID=d.IvaID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
GO

Create View [sal].[vDocInvoices]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vInvoices] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vInvTypeCust' and type='v')
	DROP VIEW [sal].[vInvTypeCust]
GO

Create View [sal].[vInvTypeCust]
As
	Select b.InvTypeID,a.CustomerID
		From [sal].[FacTypeCust] a
		Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.CustomerID
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudAccounts]
GO

Create Procedure [acc].[uspGetAccounts]
As
Begin
	Select AccountID,Name,Active=case when Entries=0 then 0 else Active end
		From [acc].[Accounts]
		Where Enabled=1
End	
GO

Create Procedure [acc].[uspAddCrudAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Accounts]
				(AccountID,Name,Active,Entries,CreUser)
				Select AccountID,Name,Active,Entries,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7),Name char(40),
					Active bit,Entries bit)
			Set @RetVal=(Select Top 1 AccountID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7)))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[Accounts]
				Set Name=x.Name,Active=x.Active,Entries=x.Entries,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Accounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7),Name char(40),
					Active bit,Entries bit) x
				Where a.AccountID=x.AccountID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Accounts]
			Where AccountID In (Select AccountID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AccountID char(7)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspActCrudAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Accounts] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Accounts]
			Where AccountID In (Select AccountID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AccountID char(7)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudAccounts] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[Accounts]'
		Set @Columns='AccountID,name,active,enabled,entries,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsEntry]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsEntry]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntry]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntry]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsTaxes]
GO

Create Procedure [acc].[uspUpdDocsEntry]
(
	@DocType char(2),@DocID int,
	@XmlPath varchar(100),@XmlEntity nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Delete From [acc].[Entries] Where DocID=@DocID

			Declare @EntDesc varchar(100),@SubDiaID int,@EntDate smalldatetime
			If @DocType='FC'
				Select @SubDiaID=1,@EntDate=RegDate,
					@EntDesc=Doc+DocLet+
						Right('0000'+Convert(varchar(4),DocPto),4)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+
					') '+SupplierName
					From [pur].[vInvoices] Where DocID=@DocID
			If @DocType='FV'
				Select @SubDiaID=3,@EntDate=DocDate,
					@EntDesc=Doc+DocLet+
						Right('0000'+Convert(varchar(4),DocPto),4)+
						Right('00000000'+Convert(varchar(8),DocNum),8)+
					' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+
					') '+CustomerName
					From [sal].[vInvoices] Where DocID=@DocID
			--If @DocType='RE'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='RE'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(CustomerID,5)+') '+CustomerName
			--		From [pur].[vPayments] Where DocID=@DocID
			--If @DocType='OP'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='OP'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(SupplierID,5)+') '+SupplierName
			--		From [pur].[vPayments] Where DocID=@DocID
			--If @DocType='DP'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='DP'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(BankID,5)+') '+BankName
			--		From [fin].[vDeposits] Where DocID=@DocID
			--If @DocType='TB'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='TB'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(BankID,5)+') '+BankName
			--		From [fin].[vTransBank] Where DocID=@DocID
			--If @DocType='TC'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='TC'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		' ('+dbo.ufnStrZero(CashID,5)+') '+CashName
			--		From [fin].[vTransCash] Where DocID=@DocID
			--If @DocType='PV'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='PV'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		Description
			--		From [fin].[PaymentVarE] Where DocID=@DocID
			--If @DocType='IV'
			--	Select @SubDiaID=2,@EntDate=DocDate,
			--		@EntDesc='IV'+'X'+dbo.ufnStrZero(DocPto,4)+dbo.ufnStrZero(DocNum,8)+
			--		Description
			--		From [fin].[PaymentVarI] Where DocID=@DocID

			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,CreUser)
				Values (@EntDate,@EntDesc,@SubDiaID,@DocID,@UserLog)
			Declare @EntryID int=(Select Scope_Identity())
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [acc].[uspGetDocsEntry] 
	(
		@DocID int
	)
As
Begin
	Select b.AccountID,AccountName=isnull(c.Name,''),b.IsDebit,b.Amount
		From [acc].[Entries] a
		Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.DocID=@DocID
End
GO

Create Procedure [acc].[uspUpdDocsTaxes]
(
	@DocID int,@XmlPath varchar(100),
	@XmlEntity nvarchar(max),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Delete From [acc].[TaxBook] Where DocID=@DocID
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[TaxBook]
				(DocID,TaxID,Tasa,AmountGrav,AmountTax,Coeficiente)
				Select @DocID,TaxID,Tasa,AmountGrav,AmountTax,Coeficiente
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,AmountGrav money,
						AmountTax money,Coeficiente smallmoney)
					Where AmountTax>0
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsTaxes] 
	(
		@DocID int
	)
As
Begin
	Select a.DocID,a.TaxID,TaxName=isnull(b.Name,''),
		ShortName=isnull(b.ShortName,''),b.General,b.TaxTypeID,
		a.Tasa,a.AmountGrav,a.AmountTax,a.Coeficiente,
		b.AccountID,AccountName=isnull(c.Name,'')
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.DocID=@DocID
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntriesDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntriesDetails]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntries]
GO

Create Procedure [acc].[uspGetEntries]
As
Begin
	Select entryid,entdesc,entdate,docid,closed,
		subdiaid,subdianame,stdid
		From [acc].[vEntries] a
End	
GO

Create Procedure [acc].[uspAddDocsEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,StdID,Closed,CreUser)
				Select EntDate,EntDesc,SubDiaID,DocID,StdID,Closed,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int,StdID char(1),Closed bit)
			Declare @EntryID int=(Select Scope_Identity())
			Set @RetVal=Convert(char(12),(@EntryID))
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdDocsEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @EntryID int=(Select EntryID From OpenXml 
				(@iDoc,@XmlPath,2) With (EntryID int))
			Update [acc].[Entries]
				Set EntDate=x.EntDate,EntDesc=x.EntDesc,
					SubDiaID=x.SubDiaID,StdID=x.StdID,Closed=x.Closed,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Entries] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (EntryID int,EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int,StdID char(1),Closed bit) x
				Where a.EntryID=x.EntryID	
			Set @Flag=@@Rowcount
			Delete From [acc].[EntriesDetail] Where EntryID=@EntryID
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelDocsEntries] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Entries]
			Where EntryID In (Select EntryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EntryID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsEntries] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[vEntries]'
		Set @Columns='entryid,entdate,entdesc,subdiaid,docid,
			stdid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspActDocsEntries] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Entries] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Entries]
			Where EntryID In (Select EntryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EntryID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetDocsEntriesDetails] 
	(
		@EntryID int
	)
As
Begin
	Select b.AccountID,AccountName=isnull(c.Name,''),
		AmountDeb=case when b.IsDebit=1 then b.Amount else 0 end,
		AmountHab=case when b.IsDebit=1 then 0 else b.Amount end
		From [acc].[Entries] a
		Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.EntryID=@EntryID
End
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIngBrutosTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIngBrutosTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIngBrutosTypes]
GO

Create Procedure [acc].[uspGetIngBrutosTypes]
As
Begin
	Select IngBTypeID,Name
		From [acc].[IngBrutosTypes]
End	
GO

Create Procedure [acc].[uspAddCrudIngBrutosTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[IngBrutosTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudIngBrutosTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[IngBrutosTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[IngBrutosTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IngBTypeID int,Name char(30)) x
				Where a.IngBTypeID=x.IngBTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudIngBrutosTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[IngBrutosTypes]
			Where IngBTypeID In (Select IngBTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IngBTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudIngBrutosTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[IngBrutosTypes]'
		Set @Columns='IngBTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudInscGciasTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudInscGciasTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudInscGciasTypes]
GO


Create Procedure [acc].[uspGetInscGciasTypes]
As
Begin
	Select GciaTypeID,Name
		From [acc].[InscGciasTypes]
End	
GO

Create Procedure [acc].[uspAddCrudInscGciasTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[InscGciasTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudInscGciasTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[InscGciasTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[InscGciasTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GciaTypeID int,Name char(30)) x
				Where a.GciaTypeID=x.GciaTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudInscGciasTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[InscGciasTypes]
			Where GciaTypeID In (Select GciaTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (GciaTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudInscGciasTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[InscGciasTypes]'
		Set @Columns='GciaTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIva]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIva]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIva]
GO

Create Procedure [acc].[uspGetIva]
As
Begin
	Select IvaID,Name
		From [acc].[Iva]
End	
GO

Create Procedure [acc].[uspAddCrudIva]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Iva]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudIva]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[Iva]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Iva] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IvaID int,Name char(30)) x
				Where a.IvaID=x.IvaID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudIva] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Iva]
			Where IvaID In (Select IvaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IvaID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudIva] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[Iva]'
		Set @Columns='IvaID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIvaTasas]
GO

Create Procedure [acc].[uspGetIvaTasas]
(
	@TaxGroupID int
)
As
Begin
	Select IvaTasaID,Name,Tasa,IvaTypeID,IvaTypeName
		From [acc].[vIvaTasas]
		Where (@TaxGroupID=0) Or
			(@TaxGroupID=1 and ActiveSal=1) Or 
			(@TaxGroupID=2 and ActivePur=1)
End	
GO

Create Procedure [acc].[uspAddCrudIvaTasas]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[IvaTasas]
				(Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral,CreUser)
				Select Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Tasa smallmoney,IvaBookGral bit,
						ActiveSal bit,ActivePur bit,IvaTypeID tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudIvaTasas]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[IvaTasas]
				Set Name=x.Name,Tasa=x.Tasa,
					ActiveSal=x.ActiveSal,ActivePur=x.ActivePur,
					IvaTypeID=x.IvaTypeID,IvaBookGral=x.IvaBookGral,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[IvaTasas] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IvaTasaID int,Name char(30),Tasa smallmoney,
					ActiveSal bit,ActivePur bit,IvaTypeID tinyint,
					IvaBookGral bit) x
				Where a.IvaTasaID=x.IvaTasaID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudIvaTasas] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[IvaTasas]
			Where IvaTasaID In (Select IvaTasaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IvaTasaID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudIvaTasas] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Condition=replace(@Condition,',','.')
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[vIvaTasas]'
		Set @Columns='IvaTasaID,name,tasa,activesal,activepur,ivabookgral,
			ivatypeid,ivatypename,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIvaTasaTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIvaTasaTypes]
GO

Create Procedure [acc].[uspGetIvaTasaTypes]
As
Begin
	Select IvaTypeID,Name
		From [acc].[IvaTasaTypes]
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegsParIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegsParIngBrutos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRegsParIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRegsParIngBrutos]
GO

Create Procedure [acc].[uspGetRegsParIngBrutos] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProvinceID,ProvinceName=a.name,
			AccVtaID=isnull(b.AccVtaID,''),
			AccVtaName=isnull(c.Name,''),
			TaxPerID=isnull(b.TaxPerID,0),
			TaxPerName=isnull(d.Name,''),
			TaxRetID=isnull(b.TaxRetID,0),
			TaxRetName=isnull(e.Name,''),
			AgentPer=isnull(b.AgentPer,0),
			AgentRet=isnull(b.AgentRet,0),
			ExentPer=isnull(b.ExentPer,0),
			ExentRet=isnull(b.ExentRet,0),
			Tasa1Per=isnull(b.Tasa1Per,0),
			IMin1Per=isnull(b.IMin1Per,0),
			Tasa2Per=isnull(b.Tasa2Per,0),
			IMin2Per=isnull(b.IMin2Per,0),
			Tasa1Ret=isnull(b.Tasa1Ret,0),
			IMin1Ret=isnull(b.IMin1Ret,0),
			Tasa2Ret=isnull(b.Tasa2Ret,0),
			IMin2Ret=isnull(b.IMin2Ret,0),
			Adelanto=isnull(b.Adelanto,0),
			TasaAdel=isnull(b.TasaAdel,0),
			CoefAdel=isnull(b.CoefAdel,0)
			From [gen].[Provinces] a
			Left Outer Join [acc].[ParIngBrutos] b On a.ProvinceID=b.ProvinceID
			Left Outer Join [acc].[Accounts] c On b.AccVtaID=c.AccountID
			Left Outer Join [acc].[Taxes] d On b.TaxPerID=d.TaxID
			Left Outer Join [acc].[Taxes] e On b.TaxRetID=e.TaxID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdRegsParIngBrutos]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[ParIngBrutos]
				Set AccVtaID=x.AccVtaID,Adelanto=x.Adelanto,
					TaxPerID=x.TaxPerID,TaxRetID=x.TaxRetID,
					AgentPer=x.AgentPer,AgentRet=x.AgentRet,
					ExentPer=x.ExentPer,ExentRet=x.ExentRet,
				    Tasa1Per=x.Tasa1Per,IMin1Per=x.IMin1Per,
				    Tasa2Per=x.Tasa2Per,IMin2Per=x.IMin2Per,
				    Tasa1Ret=x.Tasa1Ret,IMin1Ret=x.IMin1Ret,
				    Tasa2Ret=x.Tasa2Ret,IMin2Ret=x.IMin2Ret,
					TasaAdel=x.TasaAdel,CoefAdel=x.CoefAdel,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[ParIngBrutos] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),AccVtaID char(7),
						TaxPerID int,TaxRetID int,
						AgentPer bit,AgentRet bit,
						ExentPer bit,ExentRet bit,
						Tasa1Per money,IMin1Per money,
						Tasa2Per money,IMin2Per money,
						Tasa1Ret money,IMin1Ret money,
						Tasa2Ret money,IMin2Ret money,
						Adelanto bit,TasaAdel money,CoefAdel money) x
				Where a.ProvinceID=x.ProvinceID	
			Insert Into [acc].[ParIngBrutos]
				(ProvinceID,AccVtaID,TaxPerID,TaxRetID,
					AgentPer,AgentRet,ExentPer,ExentRet,
					Tasa1Per,IMin1Per,Tasa2Per,IMin2Per,
					Tasa1Ret,IMin1Ret,Tasa2Ret,IMin2Ret,
					Adelanto,TasaAdel,CoefAdel)
				Select x.ProvinceID,x.AccVtaID,x.TaxPerID,x.TaxRetID,
					x.AgentPer,x.AgentRet,x.ExentPer,x.ExentRet,
					X.Tasa1Per,x.IMin1Per,x.Tasa2Per,x.IMin2Per,
					x.Tasa1Ret,x.IMin1Ret,x.Tasa2Ret,x.IMin2Ret,
					x.Adelanto,x.TasaAdel,x.CoefAdel
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),AccVtaID char(7),
						TaxPerID int,TaxRetID int,
						AgentPer bit,AgentRet bit,
						ExentPer bit,ExentRet bit,
						Tasa1Per money,IMin1Per money,
						Tasa2Per money,IMin2Per money,
						Tasa1Ret money,IMin1Ret money,
						Tasa2Ret money,IMin2Ret money,
						Adelanto bit,TasaAdel money,CoefAdel money) x
					Left Outer Join [acc].[ParIngBrutos] y On x.ProvinceID=y.ProvinceID
					Where y.ProvinceID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudPaymentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudPaymentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudPaymentTypes]
GO


Create Procedure [acc].[uspGetPaymentTypes]
As
Begin
	Select PayTypeID,Name,LimCred
		From [acc].[PaymentTypes]
End	
GO

Create Procedure [acc].[uspAddCrudPaymentTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[PaymentTypes]
				(Name,LimCred,CreUser)
				Select Name,LimCred,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),LimCred bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudPaymentTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[PaymentTypes]
				Set Name=x.Name,LimCred=x.LimCred,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[PaymentTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Name char(30),LimCred bit) x
				Where a.PayTypeID=x.PayTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudPaymentTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[PaymentTypes]
			Where PayTypeID In (Select PayTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PayTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudPaymentTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[PaymentTypes]'
		Set @Columns='PayTypeID,name,limcred,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudPercepcionesIBCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudPercepcionesIBCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudPercepcionesIBCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudPercepcionesIBCust]
GO

Create Procedure [acc].[uspGetCrudPercepcionesIBCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,
			CustomerID=isnull(b.CustomerID,0),Tasa=isnull(b.Tasa,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[PercepcionesIBCust] b On a.TaxID=b.TaxID
				and b.CustomerID=@EntityID
			Where a.TaxGroupID=1 and a.TaxTypeID=3 and a.Active=1
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudPercepcionesIBCust]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[PercepcionesIBCust]
				Where CustomerID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[PercepcionesIBCust]
				Set Tasa=x.Tasa,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[PercepcionesIBCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[PercepcionesIBCust]
				(CustomerID,TaxID,Tasa,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney) x
					Left Outer Join [acc].[PercepcionesIBCust] y On 
						@EntityID=y.CustomerID and x.TaxID=y.TaxID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudRetencionesIBSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudRetencionesIBSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudRetencionesIBSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudRetencionesIBSupp]
GO

Create Procedure [acc].[uspGetCrudRetencionesIBSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,SupplierID=isnull(b.SupplierID,0),
			Tasa=isnull(b.Tasa,0),Coeficiente=isnull(b.Coeficiente,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[RetencionesIBSupp] b On a.TaxID=b.TaxID
				and b.SupplierID=@EntityID
			Where a.TaxGroupID=4 and a.TaxTypeID=10 and a.Active=1
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudRetencionesIBSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[RetencionesIBSupp]
				Where SupplierID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[RetencionesIBSupp]
				Set Tasa=x.Tasa,Coeficiente=x.Coeficiente,
					UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[RetencionesIBSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,Coeficiente smallmoney) x
				Where a.SupplierID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[RetencionesIBSupp]
				(SupplierID,TaxID,Tasa,Coeficiente,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,x.Coeficiente,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,Coeficiente smallmoney) x
					Left Outer Join [acc].[RetencionesIBSupp] y On 
						@EntityID=y.SupplierID and x.TaxID=y.TaxID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudSubDialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudSubDialy]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudSubDialy]
GO

Create Procedure [acc].[uspGetSubDialy]
As
Begin
	Select SubDiaID,Name
		From [acc].[SubDialy]
End	
GO

Create Procedure [acc].[uspAddCrudSubDialy]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[SubDialy]
				(Name,EntryNo,CreUser)
				Select Name,EntryNo,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),EntryNo int)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudSubDialy]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[SubDialy]
				Set Name=x.Name,EntryNo=x.EntryNo,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[SubDialy] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SubDiaID int,Name char(30),EntryNo int) x
				Where a.SubDiaID=x.SubDiaID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudSubDialy] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[SubDialy]
			Where SubDiaID In (Select SubDiaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SubDiaID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudSubDialy] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[SubDialy]'
		Set @Columns='SubDiaID,name,entryno,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudTaxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxes]
GO

Create Procedure [acc].[uspGetTaxes]
(
	@TaxGroupID int,@TaxTypeID int
)
As
Begin
	Select a.TaxID,a.Name,a.ShortName,a.TaxTypeID,a.General,
		a.AccountID,AccountName=isnull(b.Name,'')
		From [acc].[Taxes] a
		Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
		Where (a.TaxGroupID=@TaxGroupID 
			and (a.TaxTypeID=@TaxTypeID Or @TaxTypeID=0)
			and a.Active=1) and a.Enabled=1
End	
GO

Create Procedure [acc].[uspAddCrudTaxes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Taxes]
				(Name,ShortName,Active,General,TaxTypeID,TaxGroupID,AccountID,CreUser)
				Select Name,ShortName,Active,General,TaxTypeID,TaxGroupID,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),ShortName varchar(20),
					Active bit,General bit,TaxTypeID tinyint,
					TaxGroupID tinyint,AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudTaxes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[Taxes]
				Set Name=x.Name,ShortName=x.ShortName,Active=x.Active,General=x.General,
					TaxTypeID=x.TaxTypeID,TaxGroupID=x.TaxGroupID,AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Taxes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Name char(40),ShortName varchar(20),
					Active bit,General bit,TaxTypeID tinyint,
					TaxGroupID tinyint,AccountID char(7)) x
				Where a.TaxID=x.TaxID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudTaxes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Taxes]
			Where TaxID In (Select TaxID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudTaxes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[Taxes]'
		Set @Columns='TaxID,name,shortname,active,enabled,general,taxtypeid,
			taxgroupid,accountid,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspActCrudTaxes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Taxes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Taxes]
			Where TaxID In (Select TaxID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesBank]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesBank]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesBank]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesBank]
GO

Create Procedure [acc].[uspGetCrudTaxesBank] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.BankID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesBank] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.BankID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudTaxesBank]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[TaxesBank]
				Where BankID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesBank]
				Set Active=x.Active
				From [acc].[TaxesBank] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.BankID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesBank]
				(BankID,TaxID,Active)
				Select @EntityID,x.TaxID,x.Active
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesBank] y On 
						@EntityID=y.BankID and x.TaxID=y.TaxID
					Where y.BankID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesCust]
GO

Create Procedure [acc].[uspGetCrudTaxesCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesCust] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.CustomerID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudTaxesCust]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[TaxesCust]
				Where CustomerID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesCust]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[TaxesCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesCust]
				(CustomerID,TaxID,Active,UpdUser)
				Select @EntityID,x.TaxID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesCust] y On 
						@EntityID=y.CustomerID and x.TaxID=y.TaxID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesSupp]
GO

Create Procedure [acc].[uspGetCrudTaxesSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesSupp] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudTaxesSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [acc].[TaxesSupp]
				Where SupplierID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesSupp]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[TaxesSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.SupplierID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesSupp]
				(SupplierID,TaxID,Active,UpdUser)
				Select @EntityID,x.TaxID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesSupp] y On 
						@EntityID=y.SupplierID and x.TaxID=y.TaxID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudTaxGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxGroups]
GO

Create Procedure [acc].[uspGetTaxGroups]
As
Begin
	Select TaxGroupID,Name
		From [acc].[TaxGroups]
End	
GO

Create Procedure [acc].[uspAddCrudTaxGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[TaxGroups]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudTaxGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[TaxGroups]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[TaxGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxGroupID int,Name char(30)) x
				Where a.TaxGroupID=x.TaxGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudTaxGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[TaxGroups]
			Where TaxGroupID In (Select TaxGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudTaxGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[TaxGroups]'
		Set @Columns='TaxGroupID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudTaxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxTypes]
GO

Create Procedure [acc].[uspGetTaxTypes]
As
Begin
	Select TaxTypeID,Name
		From [acc].[TaxTypes]
End	
GO

Create Procedure [acc].[uspAddCrudTaxTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[TaxTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdCrudTaxTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[TaxTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[TaxTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxTypeID int,Name char(30)) x
				Where a.TaxTypeID=x.TaxTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspDelCrudTaxTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[TaxTypes]
			Where TaxTypeID In (Select TaxTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TaxTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspGetCrudTaxTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[TaxTypes]'
		Set @Columns='TaxTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBankAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankAccounts]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankAccounts]
GO

Create Procedure [fin].[uspGetBankAccounts]
As
Begin
	Select BankID,Name,Active
		From [fin].[BankAccounts]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudBankAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathTaxes varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[BankAccounts]
				(Name,Active,CBU,BankAccount,CurrencyID,BTypeID,Hsa,Ich,CityID,
				AccountID,AccPDebID,AccPCreID,AccPTraID,CreUser)
				Select Name,Active,CBU,BankAccount,CurrencyID,BTypeID,Hsa,Ich,CityID,
					AccountID,AccPDebID,AccPCreID,AccPTraID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Ich bit,CurrencyID tinyint,
					BTypeID tinyint,AccountID char(7),CityID int,
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Declare @EntityID int=(Select BankID 
				From OpenXml (@iDoc,@XmlPath,2) With (BankID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdCrudTaxesBank] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudBankAccounts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathTaxes varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[BankAccounts]
				Set Name=x.Name,Active=x.Active,CBU=x.CBU,
					BankAccount=x.BankAccount,
					CurrencyID=x.CurrencyID,BTypeID=x.BTypeID,
					Hsa=x.Hsa,Ich=x.Ich,CityID=x.CityID,
					AccountID=x.AccountID,AccPDebID=x.AccPDebID,
					AccPCreID=x.AccPCreID,AccPTraID=x.AccPTraID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit,CBU char(22),
					BankAccount char(15),Hsa tinyint,Ich bit,CurrencyID tinyint,
					BTypeID tinyint,AccountID char(7),CityID int,
					AccPDebID char(7),AccPCreID char(7),AccPTraID char(7)) x
				Where a.BankID=x.BankID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select BankID 
				From OpenXml (@iDoc,@XmlPath,2) With (BankID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdCrudTaxesBank] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudBankAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[BankAccounts]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspActCrudBankAccounts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[BankAccounts] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[BankAccounts]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudBankAccounts] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vBankAccounts]'
		Set @Columns='BankID,name,active,enabled,cityid,cityname,
			citypostalcode,provinceid,provincename,bankaccount,
			cbu,currencyid,currencyname,currency,
			btypeid,btypename,accountid,accpdebid,accpcreid,accptraid,
			hsa,ich,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBankAccountTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankAccountTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankAccountTypes]
GO

Create Procedure [fin].[uspGetBankAccountTypes]
As
Begin
	Select BTypeID,Name
		From [fin].[BankAccountTypes]
End	
GO

Create Procedure [fin].[uspAddCrudBankAccountTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[BankAccountTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudBankAccountTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[BankAccountTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankAccountTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BTypeID int,Name char(30)) x
				Where a.BTypeID=x.BTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudBankAccountTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[BankAccountTypes]
			Where BTypeID In (Select BTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudBankAccountTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[BankAccountTypes]'
		Set @Columns='BTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBankExpenses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankExpenses]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBankExpenses]
GO


Create Procedure [fin].[uspGetBankExpenses]
As
Begin
	Select BExpID,Name
		From [fin].[BankExpenses]
End	
GO

Create Procedure [fin].[uspAddCrudBankExpenses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[BankExpenses]
				(Name,AccountID,Iva,Ich,Cal,CreUser)
				Select Name,AccountID,Iva,Ich,Cal,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),AccountID char(7),
						Iva bit,Ich bit,Cal bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudBankExpenses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[BankExpenses]
				Set Name=x.Name,AccountID=x.AccountID,
					Iva=x.Iva,Ich=x.Ich,Cal=x.Cal,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[BankExpenses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BExpID int,Name char(30),
					AccountID char(7),Iva bit,Ich bit,Cal bit) x
				Where a.BExpID=x.BExpID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudBankExpenses] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[BankExpenses]
			Where BExpID In (Select BExpID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BExpID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudBankExpenses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[BankExpenses]'
		Set @Columns='BExpID,name,accountid,iva,ich,cal,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudBanks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBanks]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudBanks]
GO

Create Procedure [fin].[uspGetBanks]
As
Begin
	Select BankID,Name,Active
		From [fin].[Banks]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudBanks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[Banks]
				(BankID,Name,Active,CreUser)
				Select BankID,Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit)
			Set @RetVal=(Select Top 1 BankID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID varchar(30)))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudBanks] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[Banks]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudBanks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[Banks]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Banks] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Name varchar(50),Active bit) x
				Where a.BankID=x.BankID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspActCrudBanks] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[Banks] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[Banks]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudBanks] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[Banks]'
		Set @Columns='Bankid,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudCash]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCash]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCash]
GO

Create Procedure [fin].[uspGetCash]
As
Begin
	Select CashID,Name,CurrencyName,Active
		From [fin].[vCash]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudCash]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[Cash]
				(Name,Active,CurrencyID,AccountID,CreUser)
				Select Name,Active,CurrencyID,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,CurrencyID tinyint,AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudCash]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[Cash]
				Set Name=x.Name,Active=x.Active,
					CurrencyID=x.CurrencyID,AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Cash] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CashID int,Name char(30),Active bit,
					CurrencyID tinyint,AccountID char(7)) x
				Where a.CashID=x.CashID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudCash] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[Cash]
			Where CashID In (Select CashID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CashID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspActCrudCash] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[Cash] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[Cash]
			Where CashID In (Select CashID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CashID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudCash] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCash]'
		Set @Columns='CashID,name,active,enabled,
			currencyid,currencyname,accountid,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCheckPBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCheckPBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCheckPBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCheckPBook]
GO

Create Procedure [fin].[uspGetCrudCheckPBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCheckPBook]'
		Set @Columns='TBankID,bankid,bankname,CheckNum,checkdate,depodate,
			bankdate,hsa,docid,doc,stdid,currency,currencyid,cityid,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudCheckPBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[CheckPBook]
				Set CheckNum=x.CheckNum,CheckDate=x.CheckDate,
					DepoDate=x.DepoDate,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[CheckPBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int,CheckNum char(8),
						CheckDate date,DepoDate date) x
				Where a.TBankID=x.TBankID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudChecksBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudChecksBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudChecksBook]
GO

Create Procedure [fin].[uspGetChecksBook]
As
Begin
	Select CheckID,BankName,CheckNumI,CheckNumE,CheckNumC,Active
		From [fin].[vChecksBook]
		Where Enabled=1
End	
GO

Create Procedure [fin].[uspAddCrudChecksBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[ChecksBook]
				(BankID,Active,CheckNumI,CheckNumE,CheckNumc,CreUser)
				Select BankID,Active,CheckNumI,CheckNumE,CheckNumc,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BankID int,Active bit,CheckNumI char(8),
						CheckNumE char(8),CheckNumC char(8))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudChecksBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[ChecksBook]
				Set BankID=x.BankID,Active=x.Active,
					CheckNumC=x.CheckNumC,CheckNumI=x.CheckNumI,
					CheckNumE=x.CheckNumE,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[ChecksBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CheckID int,BankID int,Active bit,
					CheckNumI char(8),CheckNumE char(8),CheckNumC char(8)) x
				Where a.CheckID=x.CheckID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspActCrudChecksBook] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [fin].[ChecksBook] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [fin].[ChecksBook]
			Where BankID In (Select BankID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BankID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudChecksBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vChecksBook]'
		Set @Columns='CheckID,bankid,bankname,active,enabled,CheckNumi,CheckNume,
			CheckNumc,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCheckTBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCheckTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCheckTBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCheckTBook]
GO

Create Procedure [fin].[uspGetCrudCheckTBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCheckTBook]'
		Set @Columns='TBankID,bankid,bankname,CheckNum,checkdate,depodate,
			bankdate,hsa,docidi,doci,docido,doco,stdid,currency,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudCheckTBook]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[CheckTBook]
				Set CheckNum=x.CheckNum,CheckDate=x.CheckDate,
					DepoDate=x.DepoDate,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[CheckTBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int,CheckNum char(8),
						CheckDate date,DepoDate date) x
				Where a.TBankID=x.TBankID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudCurrencies]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCurrencies]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCurrencies]
GO

Create Procedure [fin].[uspGetCurrencies]
As
Begin
	Select CurrencyID,Name
		From [fin].[Currencies]
End	
GO

Create Procedure [fin].[uspAddCrudCurrencies]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[Currencies]
				(Name,Currency,AccountID,CreUser)
				Select Name,Currency,AccountID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Currency varchar(5),AccountID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudCurrencies]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[Currencies]
				Set Name=x.Name,Currency=x.Currency,
					AccountID=x.AccountID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[Currencies] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CurrencyID int,Name char(30),
					Currency varchar(5),AccountID char(7)) x
				Where a.CurrencyID=x.CurrencyID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudCurrencies] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[Currencies]
			Where CurrencyID In (Select CurrencyID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CurrencyID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudCurrencies] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[Currencies]'
		Set @Columns='CurrencyID,name,currency,accountid,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspAddCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspAddCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspDelCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspDelCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspActCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspActCrudTransfTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudTransfTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudTransfTypes]
GO

Create Procedure [fin].[uspGetTransfTypes]
As
Begin
	Select TTypeID,Name
		From [fin].[TransfTypes]
End	
GO

Create Procedure [fin].[uspAddCrudTransfTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [fin].[TransfTypes]
				(Name,BExpID,Ich,CreUser)
				Select Name,BExpID,Ich,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),BExpID int,Ich bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspUpdCrudTransfTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[TransfTypes]
				Set Name=x.Name,BExpID=x.BExpID,Ich=x.Ich,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[TransfTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TTypeID int,Name char(30),
						BExpID int,Ich bit) x
				Where a.TTypeID=x.TTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspDelCrudTransfTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [fin].[TransfTypes]
			Where TTypeID In (Select TTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [fin].[uspGetCrudTransfTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[TransfTypes]'
		Set @Columns='TTypeID,name,bexpid,ich,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAdmDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetAdmDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetAdmDocs]
GO

Create Procedure [gen].[uspGetAdmDocs]
As
Begin
	Select AdmDocID,Name
		From [gen].[AdmDocs]
End	
GO

Create Procedure [gen].[uspAddCrudAdmDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[AdmDocs]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudAdmDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[AdmDocs]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[AdmDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,Name varchar(50)) x
				Where a.AdmDocID=x.AdmDocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudAdmDocs] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[AdmDocs]
			Where AdmDocID In (Select AdmDocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AdmDocID char(2)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudAdmDocs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[AdmDocs]'
		Set @Columns='AdmDocID,Name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAppDocWFlow]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAppDocWFlow]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppDocWFlow]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppDocWFlow]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetAppDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetAppDocs]
GO


Create Procedure [gen].[uspGetCrudAppDocWFlow] 
	(
		@DocTyp char(2),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select StdWFlowID,DocTyp,Name,Active,OrdNum
			From [gen].[StdWFlows]
			Where DocTyp=@DocTyp
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudAppDocWFlow]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocTyp char(2),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[StdWFlows]
				Where DocTyp=@DocTyp and StdWFlowID Not In
					(Select StdWFlowID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (StdWFlowID int)) 
			Update [gen].[StdWFlows]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[StdWFlows] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StdWFlowID int,Name char(4),Active bit,OrdNum int) x
				Where a.DocTyp=@DocTyp and a.StdWFlowID=x.StdWFlowID
			Insert Into [gen].[StdWFlows]
				(DocTyp,Name,Active,OrdNum,UpdUser)
				Select @DocTyp,x.Name,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StdWFlowID int,Name char(4),Active bit,OrdNum int) x
					Left Outer Join [gen].[StdWFlows] y On 
						@DocTyp=y.DocTyp and x.StdWFlowID=y.StdWFlowID
					Where y.DocTyp Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO



Create Procedure [gen].[uspGetAppDocs]
As
Begin
	Select a.DocTyp,a.Name,a.DocType,a.PrintFormName
		From [gen].[AppDocs] a
End	
GO

Create Procedure [gen].[uspAddCrudAppDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdWFlows varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[AppDocs]
				(DocTyp,Name,DocType,PrintFormName,CreUser)
				Select DocTyp,Name,DocType,PrintFormName,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),
						DocType varchar(20),
						PrintFormName varchar(20))
			Declare @DocTyp char(2)=(Select Top 1 DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2)))
			Exec sp_xml_removedocument @iDoc
			Exec [gen].[uspUpdCrudAppDocWFlow] @XmlPathStdWFlows,@XmlEntity,@DocTyp,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudAppDocs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdWFlows varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[AppDocs]
				Set Name=x.Name,DocType=x.DocType,
					PrintFormName=x.PrintFormName,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[AppDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),Name varchar(120),
						DocType varchar(20),
						PrintFormName varchar(20)) x
				Where a.DocTyp=x.DocTyp	
			Set @Flag=@@Rowcount
			Declare @DocTyp char(2)=(Select Top 1 DocTyp 
				From OpenXml (@iDoc,@XmlPath,2) With (DocTyp char(2)))
			Exec sp_xml_removedocument @iDoc
			Exec [gen].[uspUpdCrudAppDocWFlow] @XmlPathStdWFlows,@XmlEntity,@DocTyp,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudAppDocs] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[AppDocs]
			Where DocTyp In (Select DocTyp From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocTyp char(2)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudAppDocs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[AppDocs]'
		Set @Columns='DocTyp,name,doctype,printformname,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCities]
GO

Create Procedure [gen].[uspGetCities]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec gen.uspGetCities '982',1,'marcelo'
--Exec gen.uspGetCities '7130',0,'marcelo'
--Exec gen.uspGetCities 'L',0,'marcelo'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select CityID,Name,ProvinceID,ProvinceName,PostalCode,Active
			From [gen].[vCities]
			Where Substring(Name,1,len(@SearchText))=@SearchText
				and Enabled=1
		Else
			If @SearchByID=1
				Select CityID,Name,ProvinceID,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where Convert(int,@SearchText)=CityID
					and Enabled=1
			Else
				Select CityID,Name,ProvinceID,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where len(@SearchText)=4 and
					Substring(PostalCode,1,len(@SearchText))=@SearchText
					and Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [gen].[uspAddCrudCities]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Cities]
				(Name,Active,ProvinceID,PostalCode,CreUser)
				Select Name,Active,ProvinceID,PostalCode,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,ProvinceID char(2),PostalCode varchar(8))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudCities]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Cities]
				Set Name=x.Name,Active=x.Active,
					ProvinceID=x.ProvinceID,PostalCode=x.PostalCode,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Cities] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Name char(30),Active bit,
					ProvinceID char(2),PostalCode varchar(8)) x
				Where a.CityID=x.CityID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudCities] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Cities]
			Where CityID In (Select CityID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CityID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspActCrudCities] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [gen].[Cities] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [gen].[Cities]
			Where CityID In (Select CityID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CityID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudCities] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[vCities]'
		Set @Columns='CityID,name,active,enabled,provinceid,provincename,
			postalcode,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocNums]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdRegsDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdRegsDocNums]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegsDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegsDocNums]
GO

Create Procedure [gen].[uspGetDocNums]
(
	@DocTyp char(2)
)
As
Begin
	Select DocTyp,DocLet,DocPto,DocNum,Cai,CaiExp
		From [gen].[DocNums]
		Where DocTyp=@DocTyp
			and Active=1
End	
GO

Create Procedure [gen].[uspGetRegsDocNums] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.DocLet,a.DocPto,a.DocNum,a.Cai,a.CaiExp,a.Active,
			Descrip=(Select Top 1 Name
				From [gen].[AppDocs] Where DocTyp=a.DocTyp)
			From [gen].[DocNums] a
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdRegsDocNums]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[DocNums]	
				Where DocTyp+DocLet+Right('0000'+Convert(varchar(4),DocPto),4) Not In 
				(Select DocTyp+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)
				From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),DocPto int))
			Update [gen].[DocNums]
				Set DocNum=x.DocNum,Active=x.Active,
					Cai=x.Cai,CaiExp=x.CaiExp,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[DocNums] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),DocPto int,DocNum int,
						Active bit,Cai char(14),CaiExp date) x
				Where a.DocTyp=x.DocTyp and a.DocLet=x.DocLet 
					and a.DocPto=x.DocPto	
			Insert Into [gen].[DocNums]
				(DocTyp,DocLet,DocPto,DocNum,Active,Cai,CaiExp)
				Select x.DocTyp,x.DocLet,x.DocPto,x.DocNum,x.Active,x.Cai,x.CaiExp
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),DocPto int,DocNum int,
						Active bit,Cai char(14),CaiExp date) x
					Left Outer Join [gen].[DocNums] y On x.DocTyp=y.DocTyp
						and x.DocLet=y.DocLet and x.DocPto=y.DocPto
					Where y.DocNum Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocuments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddDocuments]
GO

Create Procedure [gen].[uspGetDocuments]
(
	@Doc char(15),@EntityID int,
	@DocID int output
)
As
Begin
	Set @DocID=(Select DocID From [gen].[Documents]
		Where Doc=@Doc and EntityID=@EntityID)
	If @DocID is null Set @DocID=0
End
GO

Create Procedure [gen].[uspAddDocuments]
(
	@DocLet char(1),@Doc char(2),
	@DocPto int,@DocNum int,
	@EntityID int,@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Insert Into [gen].[Documents]
				(Doc,EntityID,YDocDate)
				Values (@Doc+@DocLet+Right('0000'+Convert(varchar(4),@DocPto),4)+
					Right('00000000'+Convert(varchar(8),@DocNum),8),
					@EntityID,substring(convert(char(4),datepart(year,getdate())),3,2))
			Set @DocID=(Select Scope_Identity())
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID 
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudHolidays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetHolidays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetHolidays]
GO

Create Procedure [gen].[uspGetHolidays]
As
Begin
	Select HolidayID,Name,Bank,Logistic
		From [gen].[Holidays]
End	
GO

Create Procedure [gen].[uspAddCrudHolidays]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Holidays]
				(HolidayID,Name,Bank,Logistic,CreUser)
				Select HolidayID,Name,Bank,Logistic,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (HolidayID date,Name char(30),Bank bit,Logistic bit)
			Set @RetVal=(Select Top 1 HolidayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (HolidayID varchar(30)))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudHolidays]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Holidays]
				Set Name=x.Name,Bank=x.Bank,Logistic=x.Logistic,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Holidays] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (HolidayID date,Name char(30),Bank bit,Logistic bit) x
				Where a.HolidayID=x.HolidayID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudHolidays] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Holidays]
			Where HolidayID In (Select HolidayID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (HolidayID date))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudHolidays] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[Holidays]'
		Set @Columns='Holidayid,name,bank,logistic,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetParameters]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[SRVFileName] [varchar](100) NOT NULL DEFAULT(''),
	[SRVFilePath] [varchar](100) NOT NULL DEFAULT(''),
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[wsAfipFElect] [bit] NOT NULL DEFAULT(0),
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Create Procedure [gen].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath,
		a.IvaTasaID,a.IvaTasa,a.AccDeuID,a.AccAcrID,a.wsAfipFElect,
		IvaTaxIDSal=b.TaxID,IvaTaxIDPur=c.TaxID
		From [dbo].[Parameters] a
		Left Outer Join [acc].[Taxes] b On b.Name='IVA DEBITO FISCAL'
		Left Outer Join [acc].[Taxes] c On c.Name='IVA CREDITO FISCAL'
		Where a.ParameterID=1
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudProvinces]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetProvinces]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetProvinces]
GO

Create Procedure [gen].[uspGetProvinces]
As
Begin
	Select ProvinceID,Name
		From [gen].[Provinces]
End	
GO

Create Procedure [gen].[uspAddCrudProvinces]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Provinces]
				(ProvinceID,Name,RegionID,CreUser)
				Select ProvinceID,Name,RegionID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Name char(30),RegionID tinyint)
			Set @RetVal=(Select Top 1 ProvinceID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID varchar(30)))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudProvinces]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Provinces]
				Set Name=x.Name,RegionID=x.RegionID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Provinces] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Name char(30),RegionID tinyint) x
				Where a.ProvinceID=x.ProvinceID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudProvinces] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Provinces]
			Where ProvinceID In (Select ProvinceID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProvinceID char(2)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudProvinces] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[vProvinces]'
		Set @Columns='provinceid,name,regionid,regionname,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudRegions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegions]
GO

Create Procedure [gen].[uspGetRegions]
As
Begin
	Select RegionID,Name
		From [gen].[Regions]
End	
GO

Create Procedure [gen].[uspAddCrudRegions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[Regions]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudRegions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[Regions]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Regions] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (RegionID int,Name char(30)) x
				Where a.RegionID=x.RegionID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudRegions] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[Regions]
			Where RegionID In (Select RegionID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (RegionID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudRegions] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[Regions]'
		Set @Columns='Regionid,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudStdCausesDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudStdCausesDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudStdCausesDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudStdCausesDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetStdCauses]
GO

Create Procedure [gen].[uspGetCrudStdCausesDocs] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select StdCauseID=0,a.DocTyp,a.Name,a.DocType,
				StdD=null,StdR=null,StdP=null,StdC=null,StdA=null
				From [gen].[AppDocs] a
		Else
			Select StdCauseID=@EntityID,a.DocTyp,a.Name,a.DocType,
				b.StdD,b.StdR,b.StdP,b.StdC,b.StdA
				From [gen].[AppDocs] a
				Left Outer Join [gen].[StdCauseDocs] b On a.DocTyp=b.DocTyp
					and b.StdCauseID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudStdCausesDocs]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[StdCauseDocs]
				Set StdD=x.StdD,StdR=x.StdR,StdP=x.StdP,StdC=x.StdC,StdA=x.StdA,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[StdCauseDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),StdD bit,StdR bit,StdP bit,StdC bit,StdA bit) x
				Where a.StdCauseID=@EntityID and a.DocTyp=x.DocTyp
			Insert Into [gen].[StdCauseDocs]
				(StdCauseID,DocTyp,StdD,StdR,StdP,StdC,StdA,UpdUser)
				Select @EntityID,x.DocTyp,x.StdD,x.StdR,x.StdP,x.StdC,x.StdA,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),StdD bit,StdR bit,StdP bit,StdC bit,StdA bit) x
					Left Outer Join[gen].[StdCauseDocs]y On 
						@EntityID=y.StdCauseID and x.DocTyp=y.DocTyp
					Where y.DocTyp Is Null and
						(x.StdD is not null
							or x.StdR is not null or x.StdP is not null
							or x.StdC is not null or x.StdA is not null)
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [gen].[uspGetStdCauses]
As
Begin
	Select StdCauseID,Name,Active
		From [gen].[StdCauses]
End	
GO

Create Procedure [gen].[uspAddCrudStdCauses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdCauseDocs varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [gen].[StdCauses]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdCrudStdCauses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [gen].[StdCauses]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[StdCauses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StdCauseID int,Name char(40),Active bit) x
				Where a.StdCauseID=x.StdCauseID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspDelCrudStdCauses] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [gen].[StdCauses]
			Where StdCauseID In (Select StdCauseID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StdCauseID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspActCrudStdCauses] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [gen].[StdCauses] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [gen].[StdCauses]
			Where StdCauseID In (Select StdCauseID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StdCauseID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudStdCauses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[StdCauses]'
		Set @Columns='StdCauseID,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountManagement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsAccountManagement]
GO

Create Procedure [pur].[uspGetRegsAccountManagement] 
	(
		@SupplierID int,@State char(1),
		@DateIni char(8),@DateEnd char(8)
	)
As
Begin
	Select a.DocID,a.Doc,a.DocDate,a.AmountDoc,a.AmountPay,a.AmountPan,a.State,
		CreUser=(Select Top 1 CreUser  From [pur].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		CreDate=(Select Top 1 CreDate  From [pur].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		Note=(Select Top 1 Note  From [pur].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc)
		From [pur].[Accounts] a
		Where a.SupplierID=@SupplierID and a.State=@State
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
End
GO

Create Procedure [pur].[uspUpdRegsAccountManagement]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@XmlPathDocs varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[AccountManagement]
				(SupplierID,State,Note,CreUser)
				Select SupplierID,State,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (SupplierID int,State char(1),Note varchar(250))
			Declare @ManageID int=(Select Scope_Identity())
			Insert Into [pur].[AccountManagementDocs]
				(ManageID,DocID)
				Select @ManageID,DocID
					From OpenXml (@iDoc,@XmlPathDocs,2) With (DocID int,Selected bit)
					Where Selected=1
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsAdjustmentsAcc]
GO

Create Procedure [pur].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,invtypeid,doclet,doc,docpto,docnum,docdate,
		supplierid,suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocAdjustmentsAcc] a
End	
GO

Create Procedure [pur].[uspAddDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),@DocPto int,@DocNum int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp='AC' and Active=1)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] Where DocTyp='AC' and Active=1
			Exec [gen].[uspAddDocuments] @DocLet,'AC',@DocPto,@DocNum,0,@DocID output
			Insert Into [pur].[AdjustmentsAcc]
				(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,SupplierID,Amount,Note,CreUser)
				Select @DocID,InvTypeID,DocLet,Doc,DocPto,@DocNum,DocDate,SupplierID,Amount,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocLet char(1),InvTypeID tinyint,Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,SupplierID int,
						Amount money,Note varchar(250))
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[AdjustmentsAcc]
				Set InvTypeID=x.InvTypeID,DocLet=x.DocLet,Doc=x.Doc,
					DocPto=x.DocPto,DocNum=x.DocNum,
					SupplierID=x.SupplierID,DocDate=x.DocDate,
					Amount=x.Amount,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[AdjustmentsAcc] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,DocLet char(1),Doc char(2),
						DocPto int,DocNum int,DocDate smalldatetime,
						SupplierID int,Amount money,
						Note varchar(250),StdID char(1)) x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetDocsAdjustmentsAcc] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vDocAdjustmentsAcc]'
		Set @Columns='docid,invtypeid,doclet,doc,docpto,docnum,docdate,supplierid,
			suppliername,cityname,provinceid,amount,
			stdid,stdcauseid,stdnote,stdwflowid,note,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspActDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[AdjustmentsAcc] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudAdmDocSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudAdmDocSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudAdmDocSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudAdmDocSupp]
GO

Create Procedure [pur].[uspGetCrudAdmDocSupp] 
	(
		@EntityID int,@EntityTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,ExpDate=null
				From [pur].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select a.SupplierID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				d.Active,d.ExpDate
				From [pur].[Suppliers] a
				Left Outer Join [pur].[AdmDocTypes] b On b.SuppTypeID=@EntityTypeID
				Left Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [pur].[AdmDocSupp] d On a.SupplierID=d.SupplierID
					and b.AdmDocID=d.AdmDocID
				Where a.SupplierID=@EntityID and b.AdmDocID is not null
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudAdmDocSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[AdmDocSupp]
				Where SupplierID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [pur].[AdmDocSupp]
				Set Active=x.Active,ExpDate=x.ExpDate
				From [pur].[AdmDocSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
				Where a.SupplierID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [pur].[AdmDocSupp]
				(SupplierID,AdmDocID,Active,ExpDate)
				Select @EntityID,x.AdmDocID,x.Active,x.ExpDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
					Left Outer Join [pur].[AdmDocSupp] y On 
						@EntityID=y.SupplierID and x.AdmDocID=y.AdmDocID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypes]
GO

Create Procedure [pur].[uspGetFacTypes]
As
Begin
	Select FacTypeID,Name,InvTypeID,Active,AccAcrID
		From [pur].[FacTypes]
		Where Enabled=1
End	
GO

Create Procedure [pur].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[FacTypes]
				Set Name=x.Name,Active=x.Active,
					InvTypeID=x.InvTypeID,AccAcrID=x.AccAcrID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,AccAcrID char(7)) x
				Where a.FacTypeID=x.FacTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[FacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,AccAcrID,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypeSupp]	
GO

Create Procedure [pur].[uspGetInvTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.InvTypeID,a.Name,a.Active
				From [pur].[InvTypes] a
		Else
			Select a.SupplierID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.SupplierID=@EntityID
				Group By a.SupplierID,b.InvTypeID,c.Name,c.Active
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetFacTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.FacTypeID,a.Name,
				a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,OrdNum=0
				From [pur].[FacTypes] a
				Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.SupplierID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(b.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,a.OrdNum
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudFacTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.AccAcrID,AccAcrName=isnull(c.Name,''),
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,a.OrdNum
			From [pur].[FacTypeSupp] a
			Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
			Where a.SupplierID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudFacTypeSupp]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[FacTypeSupp]
				Where SupplierID=@EntityID and FacTypeID Not in
					(Select FacTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int) )
			Update [pur].[FacTypeSupp]
				Set Active=x.Active,AccAcrID=x.AccAcrID,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[FacTypeSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Active bit,
						AccAcrID char(7),OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [pur].[FacTypeSupp]
				(SupplierID,FacTypeID,Active,AccAcrID,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Active,
					isnull(x.AccAcrID,''),isnull(x.OrdNum,0),@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,FacTypeID int,Active bit,
						AccAcrID char(7),OrdNum tinyint) x
					Left Outer Join [pur].[FacTypeSupp] y On 
						@EntityID=y.SupplierID and x.FacTypeID=y.FacTypeID
					Where y.SupplierID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvDesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsInvDesDetail]
GO

Create Procedure [pur].[uspGetDocsInvDesDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasaID,a.IvaTasa,
			a.Price,a.Quantity,IvaTasaName=isnull(b.Name,'')
			From [pur].[InvDesDetail] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
			Where a.DocID=@DocID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspAddDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [pur].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [pur].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[InvDesDetail] 
				Where DocID=@DocID
			Insert Into [pur].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsInvoices]
GO

Create Procedure [pur].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		SupplierID,Suppliername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [pur].[vDocInvoices] a
End	
GO

Create Procedure [pur].[uspAddDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),
				@DocPto int,@DocNum int,@EntityID int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@EntityID=SupplierID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,SupplierID int)
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,@EntityID,@DocID output
			Insert Into [pur].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,RegDate,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,CreUser)
				Select @DocID,InvTypeID,FacTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					SupplierID,SuppPayID,PayTypeID,DocDate,ExpDate,FinDate,
					RegDate=case when RegDate is null or RegDate<DocDate then DocDate else RegDate end,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,
						RegDate smalldatetime,FinDate smalldatetime,
						SupplierID int,SuppPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250))				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FC',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[Invoices]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					RegDate=case when x.RegDate is null or x.RegDate<x.DocDate then x.DocDate else x.RegDate end,
					Trans=x.Trans,SupplierID=x.SupplierID,
					SuppPayID=x.SuppPayID,PayTypeID=x.PayTypeID,
					DocDate=x.DocDate,ExpDate=x.ExpDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,StdID=x.StdID,Closed=x.Closed,
					Discount1=x.Discount1,Discount2=x.Discount2,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,
						RegDate smalldatetime,FinDate smalldatetime,
						SupplierID int,SuppPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FC',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetDocsInvoices] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,regdate,findate,daysexp,daysfin,
			SupplierID,SuppPayID,paytypeid,Suppliername,
			cityname,provinceid,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cai,caiexp,note,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspActDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Invoices] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudInvTypes]
GO


Create Procedure [pur].[uspGetInvTypes]
As
Begin
	Select InvTypeID,Name,Active
		From [pur].[InvTypes]
		Where Enabled=1
End	
GO

Create Procedure [pur].[uspAddCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[InvTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[InvTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[InvTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Name char(30),Active bit) x
				Where a.InvTypeID=x.InvTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspActCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[InvTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudInvTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[InvTypes]'
		Set @Columns='InvTypeID,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAdmDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsAdmDocTypes]
GO

Create Procedure [pur].[uspGetRegsAdmDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vAdmDocTypes]'
		Set @Columns='admdocid,admdocname,supptypeid,supptypename,isrequired'
		Set @Sql='Select '+@Columns+' From '+@Source
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdRegsAdmDocTypes]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[AdmDocTypes]	
				Where Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),SuppTypeID),2) Not In 
					(Select Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),SuppTypeID),2)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID tinyint,SuppTypeID int))
			Update [pur].[AdmDocTypes]
				Set IsRequired=x.IsRequired,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[AdmDocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,SuppTypeID tinyint,
						IsRequired bit) x
				Where a.AdmDocID=x.AdmDocID	and a.SuppTypeID=x.SuppTypeID
			Insert Into [pur].[AdmDocTypes]
				(AdmDocID,SuppTypeID,IsRequired)
				Select x.AdmDocID,x.SuppTypeID,x.IsRequired
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,SuppTypeID int,IsRequired bit) x
					Left Outer Join [pur].[AdmDocTypes] y On x.AdmDocID=y.AdmDocID
						and x.SuppTypeID=y.SuppTypeID
					Where y.AdmDocID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupSupT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupSupT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupSupT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupSupT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroups]
GO

Create Procedure [pur].[uspGetSupplierGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.SuppGroupID,a.Name
		From [pur].[SupplierGroups] a
		Left Outer Join [pur].[SupplierGroupUser] b On a.SuppGroupID=b.SuppGroupID
		Where b.SuppGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pur].[SupplierGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pur].[SupplierGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.SuppGroupID,a.Name
End	
GO

Create Procedure [pur].[uspGetCrudSupplierGroupInvT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.InvTypeID,InvTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupInvT] a
		Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.SuppGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroupSupT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.SuppTypeID,SupTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupSupT] a
		Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
		Where a.SuppGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroupPayT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.PayTypeID,PayTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupPayT] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Where a.SuppGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroupProv] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.ProvinceID,ProvinceName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupProv] a
		Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
		Where a.SuppGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroupCity] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.CityID,CityName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupCity] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Where a.SuppGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select SuppGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [pur].[SupplierGroupAmoG] b On a.AmountID=b.AmountID
			and b.SuppGroupID=@EntityID
		Where a.AmountID In (1,2)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [pur].[SupplierGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.SuppGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [pur].[uspUpdCrudSupplierGroupInvT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupInvT]
				Where SuppGroupID=@EntityID and InvTypeID Not In
					(Select InvTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (InvTypeID int)) 
			Update [pur].[SupplierGroupInvT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupInvT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.InvTypeID=x.InvTypeID
			Insert Into [pur].[SupplierGroupInvT]
				(SuppGroupID,InvTypeID,Include,UpdUser)
				Select @EntityID,x.InvTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupInvT] y On 
						@EntityID=y.SuppGroupID 
						and x.InvTypeID=y.InvTypeID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroupSupT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupSupT]
				Where SuppGroupID=@EntityID and SuppTypeID Not In
					(Select SuppTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (SuppTypeID int)) 
			Update [pur].[SupplierGroupSupT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupSupT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.SuppTypeID=x.SuppTypeID
			Insert Into [pur].[SupplierGroupSupT]
				(SuppGroupID,SuppTypeID,Include,UpdUser)
				Select @EntityID,x.SuppTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupSupT] y On 
						@EntityID=y.SuppGroupID 
						and x.SuppTypeID=y.SuppTypeID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroupPayT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupPayT]
				Where SuppGroupID=@EntityID and PayTypeID Not In
					(Select PayTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PayTypeID int)) 
			Update [pur].[SupplierGroupPayT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupPayT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.PayTypeID=x.PayTypeID
			Insert Into [pur].[SupplierGroupPayT]
				(SuppGroupID,PayTypeID,Include,UpdUser)
				Select @EntityID,x.PayTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupPayT] y On 
						@EntityID=y.SuppGroupID 
						and x.PayTypeID=y.PayTypeID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroupProv]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupProv]
				Where SuppGroupID=@EntityID and ProvinceID Not In
					(Select ProvinceID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (ProvinceID char(2))) 
			Update [pur].[SupplierGroupProv]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupProv] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.ProvinceID=x.ProvinceID
			Insert Into [pur].[SupplierGroupProv]
				(SuppGroupID,ProvinceID,Include,UpdUser)
				Select @EntityID,x.ProvinceID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
					Left Outer Join [pur].[SupplierGroupProv] y On 
						@EntityID=y.SuppGroupID 
						and x.ProvinceID=y.ProvinceID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroupCity]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupCity]
				Where SuppGroupID=@EntityID and CityID Not In
					(Select CityID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CityID int)) 
			Update [pur].[SupplierGroupCity]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupCity] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.CityID=x.CityID
			Insert Into [pur].[SupplierGroupCity]
				(SuppGroupID,CityID,Include,UpdUser)
				Select @EntityID,x.CityID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupCity] y On 
						@EntityID=y.SuppGroupID 
						and x.CityID=y.CityID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroupAmoG]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupAmoG]
				Where SuppGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [pur].[SupplierGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [pur].[SupplierGroupAmoG]
				(SuppGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [pur].[SupplierGroupAmoG] y On 
						@EntityID=y.SuppGroupID 
						and x.AmountID=y.AmountID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroupUser]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[SupplierGroupUser]
				Where SuppGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [pur].[SupplierGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [pur].[SupplierGroupUser]
				(SuppGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupUser] y On 
						@EntityID=y.SuppGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.SuppGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [pur].[uspAddCrudSupplierGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathSupplierTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[SupplierGroups]
				(Name,Active,UpdUser,CreUser)
				Select Name,Active,@UserLog,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSupplierGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupSupT] @XmlPathSupplierTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathSupplierTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[SupplierGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppGroupID int,Name char(30),Active bit) x
				Where a.SuppGroupID=x.SuppGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select SuppGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (SuppGroupID int))
			Exec [pur].[uspUpdCrudSupplierGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupSupT] @XmlPathSupplierTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelCrudSupplierGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[SupplierGroups]
			Where SuppGroupID In (Select SuppGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SuppGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[SupplierGroups]'
		Set @Columns='SuppGroupID,name,active,,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSuppliers]
GO

Create Procedure [pur].[uspGetSuppliers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetSuppliers '',0,'marcelo'
--Exec pur.uspGetSuppliers 'L',0,'marcelo'
--Exec pur.uspGetSuppliers '43',0,'marcelo'
--Exec pur.uspGetSuppliers '30583783519',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.SupplierID,a.Name,b.provinceid,
				cityname=b.name,a.active,a.phone,a.cuit
				From [pur].[Suppliers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.SupplierID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.SupplierID
							and a.Enabled=1
				Else
					Select a.SupplierID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [pur].[uspAddCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathRetencionesIB varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[Suppliers]
				(Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,IngBTypeID,
					IngBInsc,AccDeuID,AccAcrID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,Discount1,Discount2,DiscFinc,NoteInv,
					VacationsDateIni,VacationsDateEnd,CreUser)
				Select Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,Discount1,Discount2,DiscFinc,NoteInv,
					VacationsDateIni,VacationsDateEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						PayTypeID tinyint,GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),DaysExp int,
						AccDeuID char(7),AccAcrID char(7),DaysFin int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),
						AddressStreet varchar(80),
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypeSupp] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathRetencionesIB varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[Suppliers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					SuppTypeID=x.SuppTypeID,TaxName=x.TaxName,
					Cuit=x.Cuit,IvaID=x.IvaID,DaysExp=x.DaysExp,
					PayTypeID=x.PayTypeID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,BankID=x.BankID,
					BankAccount=x.BankAccount,CBU=x.CBU,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,Name varchar(50),Active bit,AdmDoc bit,
						SuppTypeID tinyint,TaxName varchar(50),Cuit char(11),
						IvaID tinyint,PayTypeID tinyint,GciaTypeID tinyint,
						GciaInsc char(10),IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),DaysExp int,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),DaysFin int,
						AddressStreet varchar(80),
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date) x
				Where a.SupplierID=x.SupplierID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select SupplierID 
				From OpenXml (@iDoc,@XmlPath,2) With (SupplierID int))			
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypeSupp] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelCrudSuppliers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspActCrudSuppliers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[Suppliers]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSuppliers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(1000)
		Set @Source='[pur].[vSuppliers]'
		Set @Columns='SupplierID,name,active,enabled,admdoc,supptypeid,taxname,cuit,ivaid,
			paytypeid,daysexp,daysfin,gciatypeid,gciainsc,ingbtypeid,ingbinsc,accdeuid,
			accacrid,cai,caiexp,bankid,bankaccount,cbu,email,phone,fax,contact,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provinceid,provincename,
			schedule,note,upduser,upddate,creuser,credate,noteinv,
			accdeuname,accacrname,discount1,discount2,discfinc,
			vacations,VacationsDateIni,VacationsDateEnd' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepSuppliers]
GO
Create Procedure [pur].[uspRepSuppliers]
(
	@Filter int,
	@InvTypeID tinyint,@SuppGroupID tinyint,
	@SuppTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID char(2),@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.Discount1,a.Discount2,a.DiscFinc,
			a.VacationsDateIni,a.VacationsDateEnd,a.NoteInv,
			a.SuppTypeID,SuppTypeName=isnull(b.Name,'SIN ASIGNAR'),a.PostalCode,
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.DaysExp,a.DaysFin,a.CityID,
			CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvinceID=isnull(d.ProvinceID,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR')
			From [pur].[Suppliers] a
			Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[InscGciasTypes] g On a.GciaTypeID=g.GciaTypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.SupplierID In 
					(Select SupplierID From [pur].[vInvTypeSupp] Where InvTypeID=@InvTypeID))
				and (@SuppTypeID=0 or @SuppTypeID=a.SuppTypeID or (@SuppTypeID=100 and b.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID='' or @ProvinceID=d.ProvinceID or (@ProvinceID='ZZ' and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=100 and g.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSupplierTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierTypes]
GO


Create Procedure [pur].[uspGetSupplierTypes]
As
Begin
	Select SuppTypeID,Name
		From [pur].[SupplierTypes]
End	
GO

Create Procedure [pur].[uspAddCrudSupplierTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[SupplierTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdCrudSupplierTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[SupplierTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Name char(30)) x
				Where a.SuppTypeID=x.SuppTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspDelCrudSupplierTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pur].[SupplierTypes]
			Where SuppTypeID In (Select SuppTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SuppTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspGetCrudSupplierTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[SupplierTypes]'
		Set @Columns='SuppTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountManagement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsAccountManagement]
GO

Create Procedure [sal].[uspGetRegsAccountManagement] 
	(
		@CustomerID int,@State char(1),
		@DateIni char(8),@DateEnd char(8)
	)
As
Begin
	Select a.DocID,a.Doc,a.DocDate,a.AmountDoc,a.AmountPay,a.AmountPan,a.State,
		CreUser=(Select Top 1 CreUser  From [sal].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		CreDate=(Select Top 1 CreDate  From [sal].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc),
		Note=(Select Top 1 Note  From [sal].[AccountManagement] 
			Where DocID=a.DocID	Order By CreDate Desc)
		From [sal].[Accounts] a
		Where a.CustomerID=@CustomerID and a.State=@State
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
End
GO


Create Procedure [sal].[uspUpdRegsAccountManagement]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@XmlPathDocs varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[AccountManagement]
				(CustomerID,State,Note,CreUser)
				Select CustomerID,State,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (CustomerID int,State char(1),Note varchar(250))
			Declare @ManageID int=(Select Scope_Identity())
			Insert Into [sal].[AccountManagementDocs]
				(ManageID,DocID)
				Select @ManageID,DocID
					From OpenXml (@iDoc,@XmlPathDocs,2) With (DocID int,Selected bit)
					Where Selected=1
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsAdjustmentsAcc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsAdjustmentsAcc]
GO

Create Procedure [sal].[uspGetAdjustmentsAcc]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		customerid,customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocAdjustmentsAcc] a
End	
GO

Create Procedure [sal].[uspAddDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),@DocPto int,@DocNum int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp='AV' and Active=1)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] Where DocTyp='AV' and Active=1
			Exec [gen].[uspAddDocuments] @DocLet,'AV',@DocPto,@DocNum,0,@DocID output
			Insert Into [sal].[AdjustmentsAcc]
				(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,CustomerID,Amount,Note,CreUser)
				Select @DocID,InvTypeID,DocLet,Doc,DocPto,@DocNum,DocDate,CustomerID,Amount,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,DocLet char(1),Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,CustomerID int,
						Amount money,Note varchar(250))
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsAdjustmentsAcc]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[AdjustmentsAcc]
				Set InvTypeID=x.InvTypeID,DocLet=x.DocLet,Doc=x.Doc,
					DocPto=x.DocPto,DocNum=x.DocNum,
					customerid=x.customerid,DocDate=x.DocDate,
					Amount=x.Amount,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AdjustmentsAcc] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,DocID int,DocLet char(1),Doc char(2),
						DocPto int,DocNum int,DocDate smalldatetime,
						customerid int,Amount money,
						Note varchar(250),StdID char(1)) x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetDocsAdjustmentsAcc] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vDocAdjustmentsAcc]'
		Set @Columns='docid,doctyp,invtypeid,doclet,doc,docpto,docnum,docdate,customerid,
			customername,cityname,provinceid,amount,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,note,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspActDocsAdjustmentsAcc] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[AdjustmentsAcc] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[AdjustmentsAcc]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudAdmDocCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudAdmDocCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudAdmDocCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudAdmDocCust]
GO

Create Procedure [sal].[uspGetCrudAdmDocCust] 
	(
		@EntityID int,@EntityTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,ExpDate=null
				From [sal].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select CustomerID=@EntityID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				Active=isnull(d.Active,0),d.ExpDate
				From [sal].[Customers] a
				Left Join [sal].[AdmDocTypes] b On b.CustTypeID=@EntityTypeID
				Right Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [sal].[AdmDocCust] d On a.CustomerID=d.CustomerID
					and b.AdmDocID=d.AdmDocID
				Where a.CustomerID=@EntityID and b.AdmDocID is not null
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudAdmDocCust]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[AdmDocCust]
				Where CustomerID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [sal].[AdmDocCust]
				Set Active=x.Active,ExpDate=x.ExpDate
				From [sal].[AdmDocCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
				Where a.CustomerID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [sal].[AdmDocCust]
				(CustomerID,AdmDocID,Active,ExpDate)
				Select @EntityID,x.AdmDocID,x.Active,x.ExpDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
					Left Outer Join [sal].[AdmDocCust] y On 
						@EntityID=y.CustomerID and x.AdmDocID=y.AdmDocID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAdmDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsAdmDocTypes]
GO

Create Procedure [sal].[uspGetRegsAdmDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vAdmDocTypes]'
		Set @Columns='admdocid,admdocname,custtypeid,custypename,isrequired'
		Set @Sql='Select '+@Columns+' From '+@Source
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [sal].[uspUpdRegsAdmDocTypes]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[AdmDocTypes]	
				Where Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),CustTypeID),2) Not In 
					(Select Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),CustTypeID),2)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID tinyint,CustTypeID int))
			Update [sal].[AdmDocTypes]
				Set IsRequired=x.IsRequired,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AdmDocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,CustTypeID tinyint,
						IsRequired bit) x
				Where a.AdmDocID=x.AdmDocID	and a.CustTypeID=x.CustTypeID
			Insert Into [sal].[AdmDocTypes]
				(AdmDocID,CustTypeID,IsRequired)
				Select x.AdmDocID,x.CustTypeID,x.IsRequired
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,CustTypeID int,IsRequired bit) x
					Left Outer Join [sal].[AdmDocTypes] y On x.AdmDocID=y.AdmDocID
						and x.CustTypeID=y.CustTypeID
					Where y.AdmDocID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupCutT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupCutT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupCutT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupCutT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroups]
GO

Create Procedure [sal].[uspGetCustomerGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.CustGroupID,a.Name
		From [sal].[CustomerGroups] a
		Left Outer Join [sal].[CustomerGroupUser] b On a.CustGroupID=b.CustGroupID
		Where b.CustGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [sal].[CustomerGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [sal].[CustomerGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.CustGroupID,a.Name
End	
GO

Create Procedure [sal].[uspGetCrudCustomerGroupInvT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.InvTypeID,InvTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupInvT] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.CustGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroupCutT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.CustTypeID,CustTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupCutT] a
		Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
		Where a.CustGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroupPayT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.PayTypeID,PayTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupPayT] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Where a.CustGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroupProv] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.ProvinceID,ProvinceName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupProv] a
		Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
		Where a.CustGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroupCity] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.CityID,CityName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupCity] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Where a.CustGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CustGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [sal].[CustomerGroupAmoG] b On a.AmountID=b.AmountID
			and b.CustGroupID=@EntityID
		Where a.AmountID In (1,2)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [sal].[CustomerGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.CustGroupID=@EntityID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [sal].[uspUpdCrudCustomerGroupInvT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupInvT]
				Where CustGroupID=@EntityID and InvTypeID Not In
					(Select InvTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (InvTypeID int)) 
			Update [sal].[CustomerGroupInvT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupInvT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.InvTypeID=x.InvTypeID
			Insert Into [sal].[CustomerGroupInvT]
				(CustGroupID,InvTypeID,Include,UpdUser)
				Select @EntityID,x.InvTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupInvT] y On 
						@EntityID=y.CustGroupID 
						and x.InvTypeID=y.InvTypeID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroupCutT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupCutT]
				Where CustGroupID=@EntityID and CustTypeID Not In
					(Select CustTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CustTypeID int)) 
			Update [sal].[CustomerGroupCutT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupCutT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.CustTypeID=x.CustTypeID
			Insert Into [sal].[CustomerGroupCutT]
				(CustGroupID,CustTypeID,Include,UpdUser)
				Select @EntityID,x.CustTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupCutT] y On 
						@EntityID=y.CustGroupID 
						and x.CustTypeID=y.CustTypeID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroupPayT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupPayT]
				Where CustGroupID=@EntityID and PayTypeID Not In
					(Select PayTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PayTypeID int)) 
			Update [sal].[CustomerGroupPayT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupPayT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.PayTypeID=x.PayTypeID
			Insert Into [sal].[CustomerGroupPayT]
				(CustGroupID,PayTypeID,Include,UpdUser)
				Select @EntityID,x.PayTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupPayT] y On 
						@EntityID=y.CustGroupID 
						and x.PayTypeID=y.PayTypeID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroupProv]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupProv]
				Where CustGroupID=@EntityID and ProvinceID Not In
					(Select ProvinceID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (ProvinceID char(2))) 
			Update [sal].[CustomerGroupProv]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupProv] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.ProvinceID=x.ProvinceID
			Insert Into [sal].[CustomerGroupProv]
				(CustGroupID,ProvinceID,Include,UpdUser)
				Select @EntityID,x.ProvinceID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
					Left Outer Join [sal].[CustomerGroupProv] y On 
						@EntityID=y.CustGroupID 
						and x.ProvinceID=y.ProvinceID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroupCity]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupCity]
				Where CustGroupID=@EntityID and CityID Not In
					(Select CityID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CityID int)) 
			Update [sal].[CustomerGroupCity]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupCity] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.CityID=x.CityID
			Insert Into [sal].[CustomerGroupCity]
				(CustGroupID,CityID,Include,UpdUser)
				Select @EntityID,x.CityID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupCity] y On 
						@EntityID=y.CustGroupID 
						and x.CityID=y.CityID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroupAmoG]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupAmoG]
				Where CustGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [sal].[CustomerGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [sal].[CustomerGroupAmoG]
				(CustGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [sal].[CustomerGroupAmoG] y On 
						@EntityID=y.CustGroupID 
						and x.AmountID=y.AmountID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroupUser]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[CustomerGroupUser]
				Where CustGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [sal].[CustomerGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [sal].[CustomerGroupUser]
				(CustGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupUser] y On 
						@EntityID=y.CustGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.CustGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [sal].[uspAddCrudCustomerGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[CustomerGroups]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudCustomerGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCutT] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[CustomerGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[CustomerGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustGroupID int,Name char(30),Active bit) x
				Where a.CustGroupID=x.CustGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select CustGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustGroupID int))
			Exec [sal].[uspUpdCrudCustomerGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCutT] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudCustomerGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[CustomerGroups]
			Where CustGroupID In (Select CustGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[CustomerGroups]'
		Set @Columns='CustGroupID,name,active,,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomers]
GO

Create Procedure [sal].[uspGetCustomers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec sal.uspGetCustomers '',0,'marcelo'
--Exec sal.uspGetCustomers 'L',0,'marcelo'
--Exec sal.uspGetCustomers '111',0,'marcelo'
--Exec sal.uspGetCustomers '30999003156',0,'marcel
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.CustomerID,a.Name,b.provinceid,
				cityname=b.name,a.active,a.phone,a.cuit
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.CustomerID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.CustomerID
							and a.Enabled=1
				Else
					Select a.CustomerID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO


Create Procedure [sal].[uspAddCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathPercepcionesIB varchar(100),@XmlPathTaxes varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[Customers]
				(Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,NoteInv,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,CreUser)
				Select Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,NoteInv,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),NoteInv varchar(250),
						AddressNumber varchar(10),DaysExp int,DaysFin int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathPercepcionesIB varchar(100),@XmlPathTaxes varchar(100),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[Customers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					CustTypeID=x.CustTypeID,PayTypeID=x.PayTypeID,
					TaxName=x.TaxName,Cuit=x.Cuit,DaysExp=x.DaysExp,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),DaysFin int,
						AddressNumber varchar(10),DaysExp int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),NoteInv varchar(250),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int) x
				Where a.CustomerID=x.CustomerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select CustomerID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustomerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudCustomers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspActCrudCustomers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Customers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(600),@Sql varchar(1000)
		Set @Source='[sal].[vCustomers]'
		Set @Columns='CustomerID,name,active,enabled,admdoc,CustTypeID,paytypeid,daysexp,
			daysfin,taxname,cuit,ivaid,gciatypeid,gciainsc,ingbtypeid,ingbinsc,
			accdeuid,accacrid,addressstreet,addressnumber,addressfloor,addressnote,
			postalcode,cityid,cityname,citypostalcode,provinceid,provincename,email,
			phone,fax,contact,schedule,note,upduser,upddate,creuser,credate,
			accdeuname,accacrname,discount1,discount2,discfinc,
			vacations,vacationsdateini,vacationsdateend,noteinv,
			limcredctr,limcredinv,limcredval,limcredday' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCustomers]
GO
Create Procedure [sal].[uspRepCustomers]
(
	@Filter int,
	@InvTypeID tinyint,@CustGroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID char(2),@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.Discount1,a.Discount2,a.DiscFinc,
			a.VacationsDateIni,a.VacationsDateEnd,
			a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv,
			a.CustTypeID,CustTypeName=isnull(b.Name,'SIN ASIGNAR'),a.PostalCode,
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.DaysExp,a.DaysFin,a.CityID,
			CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvinceID=isnull(d.ProvinceID,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR')
			From [sal].[Customers] a
			Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[InscGciasTypes] g On a.GciaTypeID=g.GciaTypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.CustomerID In 
					(Select CustomerID From [sal].[vInvTypeCust] Where InvTypeID=@InvTypeID))
				and (@CustTypeID=0 or @CustTypeID=a.CustTypeID or (@CustTypeID=100 and b.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID='' or @ProvinceID=d.ProvinceID or (@ProvinceID='ZZ' and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=100 and g.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomerTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerTypes]
GO

Create Procedure [sal].[uspGetCustomerTypes]
As
Begin
	Select CustTypeID,Name
		From [sal].[CustomerTypes]
End	
GO

Create Procedure [sal].[uspAddCrudCustomerTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[CustomerTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudCustomerTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[CustomerTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[CustomerTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Name char(30)) x
				Where a.CustTypeID=x.CustTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudCustomerTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[CustomerTypes]
			Where CustTypeID In (Select CustTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudCustomerTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[CustomerTypes]'
		Set @Columns='CustTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudDocTypes]
GO

Create Procedure [sal].[uspGetDocTypes]
As
Begin
	Select DocTypeID,Name
		From [sal].[DocTypes]
End	
GO

Create Procedure [sal].[uspAddCrudDocTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[DocTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudDocTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[DocTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[DocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTypeID int,Name char(30)) x
				Where a.DocTypeID=x.DocTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudDocTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[DocTypes]
			Where DocTypeID In (Select DocTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[DocTypes]'
		Set @Columns='DocTypeID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypeCust]
GO

Create Procedure [sal].[uspGetInvTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.InvTypeID,Name=a.Name,a.Active
				From [sal].[InvTypes] a
		Else
			Select a.CustomerID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.CustomerID=@EntityID
				Group By a.CustomerID,b.InvTypeID,c.Name,c.Active
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.FacTypeID,a.Name,
			    a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,OrdNum=0
				From [sal].[FacTypes] a
				Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.CustomerID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(c.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,a.OrdNum
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.CustomerID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [sal].[uspGetCrudFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.AccAcrID,AccAcrName=isnull(c.Name,''),
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,a.OrdNum
			From [sal].[FacTypeCust] a
			Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
			Where a.CustomerID=@EntityID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudFacTypeCust]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[FacTypeCust]
				Where CustomerID=@EntityID and FacTypeID Not in
					(Select FacTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int)) 
			Update [sal].[FacTypeCust]
				Set Active=x.Active,AccAcrID=x.AccAcrID,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[FacTypeCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Active bit,
						AccAcrID char(7),OrdNum tinyint) x
				Where a.CustomerID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [sal].[FacTypeCust]
				(CustomerID,FacTypeID,Active,AccAcrID,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Active,
					isnull(x.AccAcrID,''),x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,FacTypeID int,Active bit,
						AccAcrID char(7),OrdNum tinyint) x
					Left Outer Join [sal].[FacTypeCust] y On 
						@EntityID=y.CustomerID and x.FacTypeID=y.FacTypeID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypes]
GO

Create Procedure [sal].[uspGetFacTypes]
As
Begin
	Select FacTypeID,Name,InvTypeID,Active,AccAcrID
		From [sal].[FacTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[FacTypes]
				Set Name=x.Name,Active=x.Active,
					InvTypeID=x.InvTypeID,AccAcrID=x.AccAcrID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,AccAcrID char(7)) x
				Where a.FacTypeID=x.FacTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[FacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,AccAcrID,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesDetail]
GO

Create Procedure [sal].[uspGetDocsInvDesDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasaID,a.IvaTasa,
			a.Price,a.Quantity,IvaTasaName=isnull(b.Name,'')
			From [sal].[InvDesDetail] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
			Where a.DocID=@DocID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspAddDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesDetail] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudInvTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudInvTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudInvTypes]
GO


Create Procedure [sal].[uspGetInvTypes]
As
Begin
	Select InvTypeID,Name,Active
		From [sal].[InvTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdCrudInvTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[InvTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[InvTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Name char(30),Active bit) x
				Where a.InvTypeID=x.InvTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspActCrudInvTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[InvTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[InvTypes]
			Where InvTypeID In (Select InvTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (InvTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetCrudInvTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[InvTypes]'
		Set @Columns='InvTypeID,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActDocsInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvoices]
GO

Create Procedure [sal].[uspGetInvoices]
As
Begin
	Select docid,doclet,doc,docpto,docnum,docdate,
		CustomerID,customername,provinceid,cityname,
		amount,stdid,detour,complaint,ticket
		From [sal].[vDocInvoices] a
End	
GO

Create Procedure [sal].[uspAddDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int,@DocLet char(1),@Doc char(2),
				@DocPto int,@DocNum int,@EntityID int
			Select Top 1 @DocLet=DocLet,@Doc=Doc,@DocPto=DocPto,@DocNum=DocNum,
				@EntityID=CustomerID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocLet char(1),Doc char(2),DocPto int,DocNum int,CustomerID int)
			Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
			Update [gen].[DocNums] Set DocNum=DocNum+1
				From [gen].[DocNums] 
				Where DocTyp='FV' and Active=1 and DocLet=@DocLet and DocPto=@DocPto
			Exec [gen].[uspAddDocuments] @DocLet,@Doc,@DocPto,@DocNum,0,@DocID output
			Insert Into [sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,Copies,CreUser)
				Select @DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,Amount,
					AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,AmountIFac,
					Discount1,Discount2,DiscFinc,Cai,CaiExp,Note,Copies,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						Copies tinyint)				
			Set @RetVal=Convert(char(12),@DocID)+Convert(char(8),@DocNum)
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FV',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@UserLog varchar(20),@DocID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [sal].[Invoices]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,DocTypeID=x.DocTypeID,
					DocLet=x.DocLet,Doc=x.Doc,DocPto=x.DocPto,DocNum=x.DocNum,
					Trans=x.Trans,CustomerID=x.CustomerID,
					CustPayID=x.CustPayID,PayTypeID=x.PayTypeID,
					DocDate=x.DocDate,ExpDate=x.ExpDate,FinDate=x.FinDate,Amount=x.Amount,
					AmountGrav=x.AmountGrav,AmountNGra=x.AmountNGra,AmountIva=x.AmountIva,
					AmountPIva=x.AmountPIva,AmountPIBr=x.AmountPIBr,AmountPMun=x.AmountPMun,
					AmountIInt=x.AmountIInt,AmountOTri=x.AmountOTri,AmountIFac=x.AmountIFac,
					IvaTasas=x.IvaTasas,StdID=x.StdID,Closed=x.Closed,
					Discount1=x.Discount1,Discount2=x.Discount2,DiscFinc=x.DiscFinc,
					Cai=x.Cai,CaiExp=x.CaiExp,Note=x.Note,Copies=x.Copies,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Invoices] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,Amount money,
						AmountGrav money,AmountNGra money,AmountIva money,IvaTasas int,
						AmountPIva money,AmountPIBr money,AmountPMun money,
						AmountIInt money,AmountOTri money,AmountIFac money,
						Discount1 smallmoney,Discount2 smallmoney,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						Copies tinyint,StdID char(1),Closed bit)  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [acc].[uspUpdDocsEntry] 'FV',@DocID,@XmlPathEntry,@XmlEntity,@UserLog
			Exec [acc].[uspUpdDocsTaxes] @DocID,@XmlPathTaxes,@XmlEntity,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspDelDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspGetDocsInvoices] 
	(
		@Condition varchar(7000),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(8000)
		Set @Source='[sal].[vDocInvoices]'
		Set @Columns='docid,doctyp,invtypeid,factypeid,doctypeid,doclet,doc,docpto,docnum,
			trans,docdate,expdate,findate,daysexp,daysfin,
			concepto,perserini,perserend,
			CustomerID,CustPayID,paytypeid,customername,
			cityname,provinceid,amount,amountgrav,amountngra,amountiva,ivatasas,
			amountpiva,amountpibr,amountpmun,amountiint,amountotri,amountifac,
			discount1,discount2,discfinc,cai,caiexp,note,noteheader,notefooter,copies,
			detourid,detour,complaintid,complaint,ticketid,ticket,
			stdid,stdcauseid,stdnote,stdwflowid,closed,upduser,upddate,creuser,credate,
			gln,cuit,ivaname,paytypename,address,postalcode,provincename,
			obsadicionales1,obsadicionales2,obsadicionales3,
			obsadicionales4,obsadicionales5,obsadicionales6,tmpnum' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspActDocsInvoices] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Invoices] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Invoices]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepInvoicesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepInvoicesDet]
GO

Create Procedure [pur].[uspRepInvoicesDet]
(
	@SupplierID int,
	@InvTypeID tinyint,@PayTypeID tinyint,
	@SuppGrouID tinyint,@SuppTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocDate,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,a.Amount,
			a.SupplierID,SupplierName=isnull(b.Name,''),
			InvTypeName=isnull(c.Name,''),PayTypeName=isnull(d.Name,''),
			CityName=isnull(f.Name,''),	ProvinceID=isnull(f.ProvinceID,''),
			ProvinceName=isnull(f.ProvinceName,'')
			From [pur].[Invoices] a
			Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
			Left Outer Join [pur].[InvTypes] c On a.InvTypeID=c.InvTypeID
			Left Outer Join [acc].[PaymentTypes] d On a.PayTypeID=d.PayTypeID
			Left Outer Join [pur].[SupplierTypes] e On b.SuppTypeID=e.SuppTypeID
			Left Outer Join [gen].[vCities] f On b.CityID=f.CityID
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
				and (@SuppTypeID=0 or @SuppTypeID=b.SuppTypeID)
				and (@ProvinceID='' or @ProvinceID=f.ProvinceID)
				and (rtrim(@Doc)='' or a.Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvDesCheck_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvDesCheck]'))
	DROP INDEX [IX_salInvDesCheck_ID_PERIOD_COLUMNS] ON [his].[salInvDesCheck]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesCheck' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[InvDesCheck] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[InvDesCheck]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvDesCheck' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvDesCheck]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesCheck' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvDesCheck]
GO

CREATE TABLE [sal].[InvDesCheck](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[TBankID] [int] NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[AmountExp] [money] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvDesCheck] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TBankID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvDesCheck] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvDesCheck] ADD CONSTRAINT [DF_InvDesCheck_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[InvDesCheck]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[InvDesCheck]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesCheck))   
GO

CREATE NONCLUSTERED INDEX IX_salInvDesCheck_ID_PERIOD_COLUMNS   
   ON his.salInvDesCheck (ValidFrom, ValidTo, DocID, TBankID);   
GO

IF EXISTS(SELECT 1 from sys.views where name='vInvDesCheck' and type='v')
	DROP VIEW [sal].[vInvDesCheck]
GO

Create View [sal].[vInvDesCheck]
As
	Select a.DocID,a.Item,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
		b.BankName,b.City,b.Currency,b.CheckNum,b.CheckDate,b.Amount
		From [sal].[InvDesCheck] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesCheck]
GO

Create Procedure [sal].[uspGetDocsInvDesCheck]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
			a.BankName,a.City,a.Currency,a.CheckNum,a.CheckDate,
			a.Amount,IvaTasaName=isnull(b.Name,'')
		From [sal].[vInvDesCheck] a
		Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
		Where a.DocID=@DocID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [sal].[uspAddDocsInvDesCheck]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesCheck]
				(DocID,Item,TBankID,IvaTasaID,IvaTasa,AmountExp)
				Select @DocID,x.Item,x.TBankID,x.IvaTasaID,
					x.IvaTasa,x.AmountExp
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,TBankID int,IvaTasaID int,
						IvaTasa smallmoney,AmountExp money) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvDesCheck]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesCheck] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesCheck]
				(DocID,Item,TBankID,IvaTasaID,IvaTasa,AmountExp)
				Select @DocID,x.Item,x.TBankID,x.IvaTasaID,
					x.IvaTasa,x.AmountExp
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,TBankID int,IvaTasaID int,
						IvaTasa smallmoney,AmountExp money) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


