Create Schema his
GO

CREATE TYPE [dbo].[DocPrinter] FROM [varchar](200) NOT NULL
CREATE TYPE [dbo].[Active] FROM [bit] NULL 
CREATE TYPE [dbo].[FileTypeID] FROM [int] NOT NULL
CREATE TYPE [dbo].[FileID] FROM [int] NOT NULL
GO

CREATE TYPE [dbo].[UserName] FROM [varchar](20) NOT NULL
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[UserName]' , @futureonly='futureonly'
GO
Create Type [dbo].[CreUser] From [varchar](20) Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflUser]', @objname=N'[dbo].[CreUser]' , @futureonly='futureonly'
GO
Create Type [dbo].[CreDate] From [datetime] Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflDate]', @objname=N'[dbo].[CreDate]' , @futureonly='futureonly'
GO
Create Type [dbo].[UpdUser] From [varchar](20) Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[UpdUser]' , @futureonly='futureonly'
GO
Create Type [dbo].[UpdDate] From [datetime] Null
GO

CREATE TYPE KeyTable AS TABLE ([Key] INT)
GO




