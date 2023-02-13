CREATE TYPE [gen].[DocTyp] FROM [char](2) NOT NULL
CREATE TYPE [gen].[AdmDocID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[RegionID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[CityID] FROM [int] NOT NULL
CREATE TYPE [gen].[PostalCode] FROM [varchar](8) NULL
CREATE TYPE [gen].[State] FROM [char](1) NOT NULL
CREATE TYPE [gen].[StdID] FROM [char](1) NOT NULL
CREATE TYPE [gen].[StdWFlowID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[StdCauseID] FROM [int] NOT NULL
CREATE TYPE [gen].[DocID] FROM [int] NOT NULL
CREATE TYPE [gen].[DocAccount] FROM [char](16) NOT NULL
CREATE TYPE [gen].[Doc] FROM [char](2) NOT NULL
CREATE TYPE [gen].[DocLet] FROM [char](1) NOT NULL
CREATE TYPE [gen].[DocPto] FROM [int] NOT NULL
CREATE TYPE [gen].[DocNum] FROM [int] NOT NULL
CREATE TYPE [gen].[DocDate] FROM [smalldatetime] NOT NULL
CREATE TYPE [gen].[DocTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[Amount] FROM [money] NOT NULL 
CREATE TYPE [gen].[InvTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[FacTypeID] FROM [int] NOT NULL
CREATE TYPE [gen].[FacItemID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[Closed] FROM [bit] NOT NULL 
CREATE TYPE [gen].[ManageID] FROM [int] NOT NULL
CREATE TYPE [gen].[AmountID] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[Severity] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[Item] FROM [int] NOT NULL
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
CREATE TYPE [gen].[WhatsApp] From [varchar](20) NOT NULL
CREATE TYPE [gen].[Contact] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Schedule] From [varchar](200) NOT NULL
CREATE TYPE [gen].[Note] From [varchar](250) NOT NULL
CREATE TYPE [gen].[DNI] FROM [varchar](8) NOT NULL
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
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[WhatsApp]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[DNI]'
GO
