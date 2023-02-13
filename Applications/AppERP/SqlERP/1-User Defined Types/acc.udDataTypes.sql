CREATE TYPE [acc].[AccountID] FROM [char](7) NOT NULL
CREATE TYPE [acc].[SubDiaID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[IvaID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[GciaTypeID] FROM [int] NOT NULL
CREATE TYPE [acc].[IngBTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[TaxID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[EntryID] FROM [int] NOT NULL
CREATE TYPE [acc].[CUIT] FROM [char](11) NOT NULL
CREATE TYPE [acc].[CUIL] FROM [char](11) NOT NULL
CREATE TYPE [acc].[IngBInsc] FROM [char](10) NOT NULL	-- 021-229953-5 
CREATE TYPE [acc].[GciaInscID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[GciaInsc] FROM [char](10) NOT NULL
CREATE TYPE [acc].[GciaComm] FROM [smallmoney] NOT NULL
CREATE TYPE [acc].[PayTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[PayMethID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[IvaTasaID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[TaxGroupID] FROM [tinyint] NOT NULL
CREATE TYPE [acc].[TaxTypeID] FROM [tinyint] NOT NULL
GO

CREATE TYPE [acc].[CbteTipo] FROM [int] NOT NULL
CREATE TYPE [acc].[Cai] FROM [char](14) NOT NULL
CREATE TYPE [acc].[CaiExp] FROM [date] NULL
GO

EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[AccountID]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[Cuit]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[Cuil]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[GciaInsc]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[IngBInsc]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[acc].[Cai]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[IvaID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[GciaTypeID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[IngBTypeID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[GciaInscID]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[GciaComm]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflInt]', @objname=N'[acc].[CbteTipo]'
GO