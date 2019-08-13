Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('MARCELO.CORNEJO','marcelo.cornejo@256Bytes.com.ar',1,0,1,1)	
Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('CLAUDIA.MARSHALL','claudia.marshall@256Bytes.com.ar',1,6,2,4)	
GO

Insert Into dbo.UserGroups (Name) values ('SISTEMAS')
Insert Into dbo.UserGroups (Name) values ('ADMINISTRACION')

Set Identity_Insert [dbo].[UserProfiles] On
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (1,'ADMINISTRADOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (2,'DIRECTOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (3,'GERENTE')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (4,'SUPERVISOR')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (5,'CALIFICADO')
Insert Into [dbo].[UserProfiles] (UserProfileID,Name) values (6,'PRINCIPIANTE')
Set Identity_Insert [dbo].[UserProfiles] Off

Set Identity_Insert [dbo].[UserLevels] On
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (1,'ADMINISTRADOR')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (2,'SUPERVISOR')
Insert Into [dbo].[UserLevels] (UserLevelID,Name) values (3,'ESTANDARD')
Set Identity_Insert [dbo].[UserLevels] Off
GO
