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
Create Schema tmp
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
