Create Default [dbo].[dflUser] as upper(substring(suser_sname(),charindex('\',suser_sname())+1,
	len(suser_sname())-charindex('\',suser_sname())))
GO	
Create Default [dbo].[dflDate] as getdate()	
GO
Create Default [dbo].[dflInt] as 0
GO
Create Default [dbo].[dflBit] as 0
GO
Create Default [dbo].[dflChar] as ''
GO
Create Default [dbo].[dflOne] as 1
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
CREATE TYPE [dbo].[Active] FROM [bit] NOT NULL 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflOne]', @objname=N'[dbo].[Active]' , @futureonly='futureonly'
GO

CREATE TYPE [dbo].[Address] From [varchar](200) NOT NULL
CREATE TYPE [dbo].[City] From [varchar](50) NOT NULL
CREATE TYPE [dbo].[Province] From [varchar](20) NOT NULL
CREATE TYPE [dbo].[PostalCode] FROM [varchar](8) NULL
CREATE TYPE [dbo].[Email] From [varchar](200) NOT NULL
CREATE TYPE [dbo].[Phone] From [varchar](200) NOT NULL
GO

EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[Address]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[City]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[Province]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[PostalCode]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[Email]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[Phone]' 
GO

CREATE TYPE [dbo].[UserID] From [int] NOT NULL
CREATE TYPE [dbo].[UserRoleID] From [tinyint] NOT NULL
CREATE TYPE [dbo].[UserLevelID] From [tinyint] NOT NULL
CREATE TYPE [dbo].[UserGroupID] From [tinyint] NOT NULL
CREATE TYPE [dbo].[UserProfileID] From [tinyint] NOT NULL
CREATE TYPE [dbo].[MenuID] From [int] NOT NULL
GO

