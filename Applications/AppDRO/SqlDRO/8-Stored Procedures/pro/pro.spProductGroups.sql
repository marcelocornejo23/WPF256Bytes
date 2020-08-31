IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroups]
GO

Create Or Alter Procedure [pro].[uspGetCrudProductGroupsDetail] 
(
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select GroupName,EntityID,EntityName,Include,Exclude,OrdNum
			From [pro].[ufnGetProductGroupsDetail](@EntityID)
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

Create Or Alter Procedure [pro].[uspUpdCrudProductGroupsDetail]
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
			Delete a From [pro].[ProductGroupsDetail] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (GroupName varchar(30),EntityID int) x
					On a.Groupid=@EntityID
						and a.GroupName=x.GroupName
						and a.EntityID=x.EntityID
				Where a.GroupID=@EntityID
					and x.EntityID is null

			Update [pro].[ProductGroupsDetail]
				Set Include=case when x.Include='True' then 1
						when x.Exclude='True' then 0 end,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductGroupsDetail] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GroupName varchar(30),EntityID int,
						Include varchar(5),Exclude varchar(5)) x
				Where a.GroupID=@EntityID
					and a.GroupName=x.GroupName
					and a.EntityID=x.EntityID

			Insert Into [pro].[ProductGroupsDetail]
				(GroupID,GroupName,EntityID,Include,UpdUser)
				Select @EntityID,x.GroupName,x.EntityID,
					Include=case when x.Include='True' then 1
						when x.Exclude='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (GroupName varchar(30),EntityID int,
						Include varchar(5),Exclude varchar(5)) x
					Left Outer Join [pro].[ProductGroupsDetail] y On y.GroupID=@EntityID
						and x.GroupName=y.GroupName
						and x.EntityID=y.EntityID
					Where case 
						when x.Include='True' and x.Exclude='False' then 1 
						when x.Include='False' and x.Exclude='True' then 1 
						else 0 end=1 
						and y.GroupID Is Null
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

Create Or Alter Procedure [pro].[uspAddCrudProductGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathGroupsDetail varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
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
			Insert Into [pro].[ProductGroups]
				(Name,Active,UpdUser,CreUser)
				Select Name,Active,@UserLog,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pro].[uspUpdCrudProductGroupsDetail] @XmlPathGroupsDetail,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pro].[uspUpdCrudProductGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathGroupsDetail varchar(100),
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
			Update [pro].[ProductGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GroupID int,Name char(30),Active bit) x
				Where a.GroupID=x.GroupID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select GroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (GroupID int))
			Exec sp_xml_removedocument @iDoc
			Exec [pro].[uspUpdCrudProductGroupsDetail] @XmlPathGroupsDetail,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pro].[uspDelCrudProductGroups] 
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
		Delete From [pro].[ProductGroups]
			Where GroupID In (Select GroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (GroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [pro].[uspGetCrudProductGroups] 
(
		@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[ProductGroups]'
		Set @Columns='GroupID,name,active,enabled,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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



