CREATE TYPE [snt].[AGentID] FROM [int] NOT NULL
CREATE TYPE [snt].[TransNum] FROM [bigint] NOT NULL
CREATE TYPE [snt].[ATypeID] FROM [tinyint] NOT NULL
CREATE TYPE [snt].[ITypeID] FROM [tinyint] NOT NULL
CREATE TYPE [snt].[AnexoID] FROM [tinyint] NOT NULL
CREATE TYPE [snt].[ErrorID] FROM [int] NOT NULL
CREATE TYPE [snt].[EventTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [snt].[EventID] FROM [int] NOT NULL
CREATE TYPE [snt].[SNTInf] FROM [bit] NOT NULL
CREATE TYPE [snt].[SNTApp] FROM [bit] NOT NULL
CREATE TYPE [snt].[Gln] FROM [char](13) NOT NULL
CREATE TYPE [snt].[EventGroupID] FROM [tinyint] NOT NULL
GO

EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[snt].[Gln]' 
GO