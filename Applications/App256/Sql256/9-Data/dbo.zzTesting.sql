Delete From dbo.PadMenu
Delete From dbo.Menu
delete from dbo.MenuUsers

DBCC CHECKIDENT ('[PadMenu]', RESEED, 0)

Set Identity_Insert dbo.PadMenu On
Insert Into dbo.PadMenu	
	(padid,name,icon,OrdNum)
	Values (99,'Testing','Microscope',1)
Set Identity_Insert dbo.PadMenu Off

	
--DBCC CHECKIDENT ('[Menu]', RESEED, 0)

Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,0,'Testing-0','App256','None','ucTesting0','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,1,'Testing-1','App256','None','ucTesting1','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,2,'Testing-2','App256','None','ucTesting2','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,3,'Testing-3','App256','None','ucTesting3','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,4,'Testing-4','App256','None','ucTesting4','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,5,'Testing-5','App256','None','ucTesting5','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,6,'Testing-6','App256','None','ucTesting6','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,7,'Testing-7','App256','None','ucTesting7','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,8,'Testing-8','App256','None','ucTesting8','')
Insert Into dbo.Menu	
	(PadID,OrdNum,Header,AssemblyName,ParentControl,UserControl,Icon)
	Values (99,9,'Testing-9','App256','None','ucTesting9','')


Update dbo.Menu set Icon='Crud' From dbo.Menu Where ParentControl='ucCrud' and icon=''
Update dbo.Menu set Icon='Report' From dbo.Menu Where ParentControl='ucReps' and icon=''
Update dbo.Menu set Icon='Process' From dbo.Menu Where ParentControl='ucProc' and icon=''
Update dbo.Menu set Icon='Document' From dbo.Menu Where ParentControl='ucDoc' and icon=''
GO

Delete From dbo.MenuUsers Where UserID=1

Insert Into dbo.MenuUsers 
	(UserID,MenuID,OrdNum,IsOpen)
	Select 1,MenuID,OrdNum,0
		From dbo.Menu Where PadID=99


insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen) values (2,1,1,0)
insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen) values (2,2,3,0)
insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen) values (2,3,4,0)
insert into dbo.MenuUsers 
	(userid,menuid,ordnum,isopen) values (2,6,2,0)
GO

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
GO			

Update dbo.Users 
	Set themeid=5
	From dbo.Users
	Where userid=2
GO


