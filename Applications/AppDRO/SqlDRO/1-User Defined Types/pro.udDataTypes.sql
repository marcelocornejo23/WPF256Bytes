CREATE TYPE [pro].[ProductID] FROM [int] NOT NULL
CREATE TYPE [pro].[PTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [pro].[HTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [pro].[Troquel] FROM [char](7) NOT NULL
CREATE TYPE [pro].[Certificate] FROM [char](7) NOT NULL
CREATE TYPE [pro].[BarCode] FROM [char](13) NOT NULL
CREATE TYPE [pro].[Gtin] FROM [char](14) NOT NULL
CREATE TYPE [pro].[BatchID] FROM [int] NOT NULL
CREATE TYPE [pro].[Batch] FROM [varchar](20) NOT NULL
CREATE TYPE [pro].[ExpDate] FROM [char](4) NOT NULL
CREATE TYPE [pro].[VtoDate] FROM [date] NOT NULL
CREATE TYPE [pro].[CTempID] FROM [tinyint] NOT NULL
CREATE TYPE [pro].[Units] FROM [int] NOT NULL
CREATE TYPE [pro].[SerialID] FROM [int] NOT NULL
CREATE TYPE [pro].[PackID] FROM [int] NOT NULL
CREATE TYPE [pro].[TraceCode] FROM [varchar](38) NOT NULL
CREATE TYPE [pro].[LabelCode] FROM [varchar](100) NOT NULL
CREATE TYPE [pro].[UnitFrac] FROM [int] NOT NULL
CREATE TYPE [pro].[UnitPack] FROM [int] NOT NULL
CREATE TYPE [pro].[UnitItem] FROM [int] NOT NULL
CREATE TYPE [pro].[Fragile] FROM [bit] NOT NULL
CREATE TYPE [pro].[ProdGroupID] FROM [tinyint] NOT NULL
GO

EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[pro].[Troquel]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[pro].[Certificate]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[pro].[BarCode]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[pro].[Gtin]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[pro].[Certificate]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflOne]', @objname=N'[pro].[UnitFrac]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflOne]', @objname=N'[pro].[UnitPack]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflOne]', @objname=N'[pro].[UnitItem]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflOne]', @objname=N'[pro].[CTempID]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflOne]', @objname=N'[pro].[Units]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflBit]', @objname=N'[pro].[Fragile]' 
GO