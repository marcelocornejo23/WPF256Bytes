Delete From dbo.PadMenu
Delete From dbo.Menu
delete from dbo.MenuUsers

DBCC CHECKIDENT ('[PadMenu]', RESEED, 0)

Set Identity_Insert dbo.PadMenu On
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (99,'Clipper','Microscope',1)
Set Identity_Insert dbo.PadMenu Off

	
--DBCC CHECKIDENT ('[Menu]', RESEED, 0)

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,1,'Clipper-1','App256','None','ucClipper1','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,2,'Clipper-2','App256','None','ucClipper2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,3,'Clipper-3','App256','None','ucClipper3','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,4,'Clipper-4','App256','None','ucClipper4','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,5,'Clipper-5','App256','None','ucClipper5','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,6,'Clipper-6','App256','None','ucClipper6','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,7,'Clipper-7','App256','None','ucClipper7','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,8,'Clipper-8','App256','None','ucClipper8','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,9,'Clipper-9','App256','None','ucClipper9','')


Update dbo.Menu set Icon='Crud' From dbo.Menu Where ParentControl='ucCrud' and icon=''
Update dbo.Menu set Icon='Report' From dbo.Menu Where ParentControl='ucReps' and icon=''
Update dbo.Menu set Icon='Process' From dbo.Menu Where ParentControl='ucProc' and icon=''
Update dbo.Menu set Icon='Document' From dbo.Menu Where ParentControl='ucDoc' and icon=''


Delete From dbo.MenuUsers Where UserID=1

Insert Into dbo.MenuUsers 
	(UserID,MenuID,OrdNum,IsOpen,UserGroupID)
	Select 1,MenuID,OrdNum,0,0
		From dbo.Menu Where PadID=99


insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen,UserGroupID) values (2,1,1,0,0)
insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen,UserGroupID) values (2,2,3,0,0)
insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen,UserGroupID) values (2,3,4,0,0)
insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen,UserGroupID) values (2,6,2,0,0)


Delete from dbo.Permissions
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
		Left Outer Join dbo.Permissions b On b.userid=2 and a.menuid=b.menuid 
		Where a.MenuID in (1,4,7,8,10)
			and b.MenuID is null
			

Update dbo.Users 
	Set themeid=5
	From dbo.Users
	Where userid=2
GO


