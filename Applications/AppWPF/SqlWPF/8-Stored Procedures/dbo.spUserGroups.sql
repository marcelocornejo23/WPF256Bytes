IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnGetUserGroupAdmins]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetUserGroupAdmins]
GO
Create Function [dbo].[ufnGetUserGroupAdmins]
(
	@UserLog varchar(20)
)
Returns Table
As
Return
(	
	Select a.UserGroupID From [dbo].[UserGroups] a
		Left Outer Join [dbo].[UserGroupAdmins] b On a.UserGroupID=b.UserGroupID
			and b.UserID=(Select UserID From [dbo].[Users] Where rtrim(UserName)=@UserLog)
		Where (Select case when UserGroupID=1 and UserProfileID=1 then 1 else 0 end 
			From [dbo].[Users] Where rtrim(UserName)=@UserLog)=1 
			or b.UserGroupID is not null
)
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserGroups]
GO
Create Procedure [dbo].[uspGetUserGroups]
(
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetUserGroups] 'MARCELO.CORNEJO'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserGroupID,Name,Active
			From [dbo].[UserGroups]
			Where Active=1
				and UserGroupID in (Select UserGroupID From [dbo].[ufnGetUserGroupAdmins](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
Create Procedure [dbo].[uspGetCrudUserGroups] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetCrudUserGroups] 'UserGroupID<>99999','MARCELO.CORNEJO'
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vUserGroups]'
		Set @Columns='usergroupid,name,active,enabled,printserverid,
			locationid,locationname,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition+
			' and UserGroupID in (Select UserGroupID From [dbo].[ufnGetUserGroupAdmins]('''+@UserLog+'''))'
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



IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserGroupForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserGroupForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserGroupForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserGroupForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserGroups]
GO

Create Procedure [dbo].[uspGetCrudUserGroupForms] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserGroupID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[UserGroupForms] b On a.PrintFormID=b.PrintFormID
				and b.UserGroupID=@EntityID
			Left Outer Join [dbo].[vPrinterTrays] c On b.PrintTrayID=c.PrintTrayID
			Where a.Active=1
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

Create Procedure [dbo].[uspUpdCrudUserGroupForms] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[UserGroupForms]
				Where UserGroupID=@EntityID and PrintTrayID=0
			Update [dbo].[UserGroupForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[UserGroupForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.UserGroupID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[UserGroupForms]
				(UserGroupID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[UserGroupForms] y On 
						@EntityID=y.UserGroupID and x.PrintFormID=y.PrintFormID
					Where y.UserGroupID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspAddCrudUserGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[UserGroups]
				(Name,Active,PrintServerID,LocationID,CreUser)
				Select Name,Active,PrintServerID,LocationID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,
						PrintServerID tinyint,LocationID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudUserGroupForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudUserGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[UserGroups]
				Set Name=x.Name,Active=x.Active,
					PrintServerID=x.PrintServerID,LocationID=x.LocationID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,Name char(30),Active bit,
						PrintServerID tinyint,LocationID int) x
				Where a.UserGroupID=x.UserGroupID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select UserGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (UserGroupID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudUserGroupForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudUserGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[UserGroups]
			Where UserGroupID In (Select UserGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspActCrudUserGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[UserGroups] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[UserGroups]
			Where UserGroupID In (Select UserGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

