Update [256ROS].[dbo].[PadMenu] Set OrdNum=9 Where PadID=2
Update [256ROS].[dbo].[PadMenu] Set OrdNum=8 Where PadID=1
Update [256ROS].[dbo].[PadMenu] Set Name='OSDE' Where PadID=3
GO
DECLARE @MAX INT
SELECT @MAX=ISNULL(MAX(PadID),0) From [dbo].[PadMenu]
DBCC CHECKIDENT ('[dbo].[PadMenu]', RESEED,@MAX)
GO
Insert Into [256ROS].[dbo].[PadMenu]
	(Name,Icon,OrdNum) Values ('CAMOYTE','Pills',3)
GO
Select * From [256ROS].[dbo].[PadMenu]
GO

Insert Into [256ROS].[dbo].[Menu]
	(PadID,OrdNum,SubMenu,Header,AssemblyName,ParentControl,UserControl,Icon,Parameter,UpdUser)
	Values (5,0,'','Pedidos Web','AppROS','ucRegs','cnRegsCamoyteAutorizaciones','Web','','MARCELO.CORNEJO')

Select * From [256ROS].[dbo].[Menu]
GO

Insert Into [dbo].[Permissions]
	(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
		IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)	
	Select 1,a.MenuID,1,1,1,0,1,1,1,1,1,1
		From [dbo].[Menu] a
		Left Outer Join [dbo].[Permissions] b On b.userid=1 and a.menuid=b.menuid 
		Where a.PadID=5 and b.UserID is null
GO