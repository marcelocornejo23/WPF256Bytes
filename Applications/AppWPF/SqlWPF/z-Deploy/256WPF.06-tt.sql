ALTER TABLE [dbo].[PermissionGroups] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [dbo].[Permissions] SET (SYSTEM_VERSIONING = OFF)
ALTER TABLE [dbo].[Users] SET (SYSTEM_VERSIONING = OFF)
GO

DELETE FROM [his].[dboPermissionGroups] 
DELETE FROM [his].[dboPermissions] 
DELETE FROM [his].[dboUsers] 
GO

ALTER TABLE [dbo].[PermissionGroups] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboPermissionGroups))
ALTER TABLE [dbo].[Permissions] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboPermissions))
ALTER TABLE [dbo].[Users] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboUsers))
GO
