Update [256ROS].[dbo].[PadMenu] Set OrdNum=OrdNum+1
Insert Into [256ROS].[dbo].[PadMenu]
	(Name,Icon,OrdNum) Values ('Testing','Microscope',1)
GO
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,0,'','Testing-0','AppROS','None','ucTesting0','','','MC')
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,1,'','Testing-1','AppROS','None','ucTesting1','','','MC')
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,2,'','Testing-2','AppROS','None','ucTesting2','','','MC')
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,3,'','Testing-3','AppROS','None','ucTesting3','','','MC')
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,4,'','Testing-4','AppROS','None','ucTesting4','','','MC')
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,5,'','Testing-5','AppROS','None','ucTesting5','','','MC')
GO
Update [256ROS].[dbo].[Menu] Set Header='Recetas Electronicas',ParentControl='ucRegs',UserControl='cmRegsRecetasElectronicas'
	Where Header='Testing-1'
Update [256ROS].[dbo].[Menu] Set Header='Remitos Electronicas',ParentControl='ucRegs',UserControl='cmRegsRemitosElectronicas'
	Where Header='Testing-2'
Update [256ROS].[dbo].[Menu] Set Header='Archivos de Pedidos',ParentControl='ucRegs',UserControl='cmRegsPedidosArchivos'
	Where Header='Testing-3'
Select * From [256ROS].[dbo].[PadMenu]
Select * From [256ROS].[dbo].[Menu]
GO


Delete From [dbo].[Permissions]
GO
Insert Into [dbo].[Permissions]
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 1,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From [dbo].[Menu] a
		Left Outer Join [dbo].[Permissions] b On b.userid=2 and a.menuid=b.menuid 
Insert Into [dbo].[Permissions]
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD)	
	Select 2,a.MenuID,1,1,1,0,1,1,1,1,1
		From [dbo].[Menu] a
		Left Outer Join [dbo].[Permissions] b On b.userid=2 and a.menuid=b.menuid 
GO

Delete From [dbo].[MenuUsers] 
Insert into [dbo].[MenuUsers] 
	(userid,menuid,isopen,ordnum) 
	Select a.UserID,b.MenuID,0,
		Convert(int,ltrim(str(c.OrdNum*100+b.OrdNum)))
		From [dbo].[Users] a
		Left Outer Join [dbo].[Menu] b On b.MenuID<>0
		Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
GO

Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,6,'','Test Recetas Electronicas','AppROS','ucRegs','cmRegsTestRecetasElectronicas','','','MC')
Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (3,7,'','Test Remitos Electronicas','AppROS','ucRegs','cmRegsTestRemitosElectronicas','','','MC')
GO
