IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsMenu]
GO	

Create Procedure [dbo].[uspRepMenu]
(
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select PadID,PadName,PadOrdNum,
			MenuID,SubMenu,Header,AssemblyName,
			ParentControl,UserControl,Icon,
			Parameter,OrdNum,Note,
			AccessFilterID,AccessFilterName
			From [dbo].[vMenu]
			Where PadID=@PadID OR @PadID=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetRegsMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vMenu]'
		Set @Columns='padid,padname,padordnum,
			menuid,submenu,header,assemblyname,parentcontrol,
			usercontrol,icon,parameter,ordnum,note,
			accessfilterid,accessfiltername'
		If len(@Condition)>0 and @Condition<>'0'
			Set @Condition=' Where PadID='+@Condition
		Set @Sql='Select '+@Columns+' From '+@Source+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdRegsMenu]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[Menu] Where MenuID Not In
				(Select MenuID From OpenXml (@iDoc,@XmlPath,2) With (MenuID int))
					and PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2) With (PadID int))

			Update [dbo].[Menu]
				Set PadID=x.PadID,SubMenu=x.SubMenu,Header=x.Header,
					AssemblyName=x.AssemblyName,
					ParentControl=x.ParentControl,
					UserControl=x.UserControl,Note=x.Note,
					Icon=x.Icon,Parameter=x.Parameter,OrdNum=x.OrdNum,
					AccessFilterID=x.AccessFilterID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Menu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (MenuID int,PadID int,SubMenu varchar(50),
						Header varchar(50),AssemblyName varchar(50),
						ParentControl varchar(50),AccessFilterID int,
						UserControl varchar(50),Note varchar(250),
						Icon varchar(50),Parameter varchar(20),OrdNum int) x
				Where a.MenuID=x.MenuID	

			Insert Into [dbo].[Menu]
				(PadID,SubMenu,Header,AssemblyName,ParentControl,
					UserControl,Icon,Parameter,OrdNum,Note,AccessFilterID)
				Select x.PadID,x.SubMenu,x.Header,x.AssemblyName,
					x.ParentControl,x.UserControl,x.Icon,x.Parameter,
					x.OrdNum,x.Note,x.AccessFilterID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (MenuID int,PadID int,SubMenu varchar(50),
						Header varchar(50),AssemblyName varchar(50),
						ParentControl varchar(50),AccessFilterID int,
						UserControl varchar(50),Note varchar(250),
						Icon varchar(50),Parameter varchar(20),OrdNum int) x
					Left Outer Join [dbo].[Menu] y On x.MenuID=y.MenuID
					Where y.MenuID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


