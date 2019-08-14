Delete From dbo.Users
Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('MARCELO.CORNEJO','marcelo.cornejo@256Bytes.com.ar',1,0,1,1)	
Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('CLAUDIA.MARSHALL','claudia.marshall@256Bytes.com.ar',1,6,2,4)	
GO

Delete From dbo.MenuUsers
Insert Into dbo.MenuUsers 
	(UserID,MenuID,OrdNum,IsOpen)
	Select 1,MenuID,OrdNum,0
		From dbo.Menu Where PadID in (1,2)
Insert Into dbo.MenuUsers 
	(UserID,MenuID,OrdNum,IsOpen)
	Select 2,MenuID,OrdNum,0
		From dbo.Menu Where PadID=2
GO

Delete From dbo.Permissions
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 1,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From dbo.Menu a
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 2,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From dbo.Menu a
GO