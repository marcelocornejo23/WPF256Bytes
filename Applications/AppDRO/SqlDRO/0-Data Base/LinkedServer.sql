select * from snt.TransacInf

Select * From [WS02\SQL2016].[MTSBOSCH].[TRACE].[ANMATTRANSC]


EXEC SP_ADDLINKEDSERVER
@server = 'WS02\SQL2016',
@srvproduct = '',
@provider = 'MSDASQL',
@provstr = 'DRIVER={SQL Server};SERVER=WS02\SQL2016'

Delete [256DRO].[dbo].[PermissionGroups] Where UserGroupID=11
Insert Into [256DRO].[dbo].[PermissionGroups] (UserGroupID,UserProfileID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS,UpdUser,UpdDate)
SELECT UserGroupID,UserProfileID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS,UpdUser,UpdDate 
	FROM OPENQUERY([VSBOSCH09],'SELECT * FROM [256DRO].[dbo].[PermissionGroups] Where UserGroupID=11')
GO

Delete [256DRO].[dbo].[Permissions] Where UserID In (Select UserID From [256DRO].[dbo].[Users] Where UserGroupID=11)
Insert Into [256DRO].[dbo].[Permissions] (UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS,IsCustom,UpdUser,UpdDate)
SELECT UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS,IsCustom,UpdUser,UpdDate 
	FROM OPENQUERY([VSBOSCH09],'SELECT a.* FROM [256DRO].[dbo].[Permissions] a Left Outer Join [256DRO].[dbo].[Users] b On a.UserID=b.UserID Where b.UserGroupID=11')
GO

Delete [256DRO].[dbo].[MenuUsers] Where UserID In (Select UserID From [256DRO].[dbo].[Users] Where UserGroupID=11)
Insert Into [256DRO].[dbo].[MenuUsers] (UserID,MenuID,IsOpen,OrdNum)
SELECT UserID,MenuID,IsOpen,OrdNum 
	FROM OPENQUERY([VSBOSCH09],'SELECT a.* FROM [256DRO].[dbo].[MenuUsers] a Left Outer Join [256DRO].[dbo].[Users] b On a.UserID=b.UserID Where b.UserGroupID=11')
GO

