CREATE TYPE [med].[AdmID] FROM [tinyint] NOT NULL
CREATE TYPE [med].[MedInsID] FROM [int] NOT NULL
CREATE TYPE [med].[MemberID] FROM [int] NOT NULL
CREATE TYPE [med].[MembCode] FROM [varchar](20) NOT NULL
CREATE TYPE [med].[PhysicianID] FROM [int] NOT NULL
CREATE TYPE [med].[DiagnoseID] FROM [int] NOT NULL
CREATE TYPE [med].[PresNumb] FROM [varchar](20) NOT NULL
CREATE TYPE [med].[AuthCode] FROM [varchar](20) NOT NULL
CREATE TYPE [med].[Matricula] FROM [varchar](20) NOT NULL
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[med].[AuthCode]'
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[med].[Matricula]'
GO
