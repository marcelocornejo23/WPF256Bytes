Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('MARCELO.CORNEJO','marcelo.cornejo@256Bytes.com.ar',1,0,1,1)	
Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('CLAUDIA.MARSHALL','claudia.marshall@256Bytes.com.ar',1,6,2,4)	
GO

Insert Into dbo.UserGroups (Name) values ('SISTEMAS')
Insert Into dbo.UserGroups (Name) values ('ADMINISTRACION')

Delete From [dbo].[UserProfiles]
Set Identity_Insert [dbo].[UserProfiles] On
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (1,'ADMINISTRADOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (2,'DIRECTOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (3,'GERENTE')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (4,'SUPERVISOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (5,'SENIOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (6,'JUNIOR')
Set Identity_Insert [dbo].[UserProfiles] Off

Delete From [dbo].[UserLevels]
Set Identity_Insert [dbo].[UserLevels] On
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (1,'ALTO')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (2,'MEDIO')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (3,'BASICO')
Set Identity_Insert [dbo].[UserLevels] Off
GO
