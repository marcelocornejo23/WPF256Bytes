Update dbo.UserGroups 
	Set Name='VENTAS PRIVADAS'
	From dbo.UserGroups
	Where UserGroupID=8
Insert Into dbo.UserGroups
	(name) values ('VENTAS PUBLICAS')
GO

Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ALEJANDRO.BALLARINI',1,11,5)
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ANABELLA.PESCI',1,7,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ANIBAL.BOSCH',1,9,1)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('CAROLINA.GARETTO',1,11,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('CAROLINA.SOSA',1,8,1)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('DAMIAN.PRAINO',1,11,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('DANIEL.PERELLI',1,10,2)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('E.HAUSCARRIAGUE',1,15,1)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('FABIO NOBILE',1,13,3)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('FRANCO.TUGORES',1,10,3)					
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('GRACIELA.GALLINA',1,7,1)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('JUAN.MANUEL.NAVARRO',1,11,5)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('LAURA.BETTINSOLI',1,10,1)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('LUCIANO.LAUCERI',1,11,5)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('MAXIMILIANO.BOSCH',1,4,1)										
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('RICARDO.RAMIREZ',1,11,1)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ROBERTO CALERI',1,11,5)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('SEBASTIAN.RODRIGUEZ',1,11,5)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('GUSTAVO.BOSCH',1,4,5)
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('MATIAS.GHIONE',1,4,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ADRIAN.FABIANO',1,2,3)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('GRACIELA.COSTA',1,3,1)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('LUCIANA.VESPA',1,2,1)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ROMINA.GONZALEZ',1,2,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('YANINA.ODDI',1,10,5)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('EDUARDO.TOPINO',1,6,1)				
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('GUSTAVO.SOTO',1,6,5)		
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('LUCRECIA.MECONI',1,7,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('AGUSTINA.KRESIC',1,8,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('AGUSTINA.MUÑOZ',1,8,5)								
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('BRENDA.SCARPA',1,15,5)			
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('ESTER.GIMENEZ',1,15,5)			
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('JAQUELINA.BRACONI',1,15,5)			
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('LOANA.TORRES',1,8,5)	
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('MARIA.PINTOS',1,8,5)				
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('PAULA.MONTOLIO',1,15,5)			
Insert Into dbo.Users 
	(UserName,Active,UserGroupID,UserLevelID)
	Values ('SOLANGE.AQUINO',1,15,5)								
--Insert Into dbo.Users 
--	(UserName,Active,UserGroupID,UserLevelID)
--	Values ('',1,11,5)			
	
Update dbo.Users 
	Set EMail=rtrim(LOWER(UserName))+'@drogueriabosch.com.ar'
	From dbo.Users Where EMail=''
GO	

Delete From dbo.Permissions
GO
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select b.UserID,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From dbo.Menu a
		Left Outer Join dbo.Users b On b.UserID<100
		Where b.UserLevelID=1 and b.UserGroupID in (1,4,9)
Insert Into dbo.Permissions
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD)	
	Select 2,a.MenuID,1,1,1,0,1,1,1,1,1
		From dbo.Menu a
		Left Outer Join dbo.Permissions b On b.userid=2 and a.menuid=b.menuid 
GO

Delete From dbo.MenuUsers 
Insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen) 
	Select TOP 30 b.UserID,a.MenuID,ordnum,0
		From dbo.Menu a
		Left Outer Join dbo.Users b On b.UserID<100
		Where a.ParentControl in ('ucReps','ucRegs','ucProc','ucDocs')
			and a.PadID in (13,14,21,31,32,34)
			and b.UserLevelID=1 and b.UserGroupID in (1,4,9)
	Union
	Select TOP 30 2,menuid,ordnum,0
		From dbo.Menu Where ParentControl in ('ucReps','ucDocs')
			and PadID in (13,14,21,31,32,34)
GO



