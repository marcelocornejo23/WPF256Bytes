CREATE TYPE [gen].[DiscP] FROM [decimal](10, 7) NOT NULL
CREATE TYPE [gen].[Disc0] FROM [smallmoney] NOT NULL
CREATE TYPE [gen].[Disc1] FROM [decimal](9, 7) NOT NULL
CREATE TYPE [gen].[Disc2] FROM [decimal](9, 2) NOT NULL
CREATE TYPE [gen].[Hour] FROM [char](5) NOT NULL
CREATE TYPE [gen].[WorkID] FROM [int] NOT NULL
CREATE TYPE [gen].[ColdType] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[PrepType] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[FileName] FROM [varchar](50) NOT NULL
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[FileName]' , @futureonly='futureonly'
CREATE TYPE [gen].[PanelGroupID] FROM [tinyint] NOT NULL
GO