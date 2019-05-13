Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('MARCELO.CORNEJO','marcelo.cornejo@256Bytes.com.ar',1,0,1,1)	
Insert Into dbo.Users (username,email,active,themeid,usergroupid,userlevelid) values 
	('CLAUDIA.MARSHALL','claudia.marshall@256Bytes.com.ar',1,6,2,4)	
GO

Insert Into dbo.UserGroups (Name) values ('SISTEMAS')
Insert Into dbo.UserGroups (Name) values ('ADMINISTRACION')
Insert Into [dbo].[UserLevels] (Name) values ('ADMINISTRADOR')

Insert Into [dbo].[UserLevels] (Name) values ('SUPERVISOR')
Insert Into [dbo].[UserLevels] (Name) values ('NIVEL ALTO')
Insert Into [dbo].[UserLevels] (Name) values ('NIVEL MEDIO')
Insert Into [dbo].[UserLevels] (Name) values ('NIVEL BASICO')
GO

Update dbo.Users Set Resolution='1280 x 800'
GO
