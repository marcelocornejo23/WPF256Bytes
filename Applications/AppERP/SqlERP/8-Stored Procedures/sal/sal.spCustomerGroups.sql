IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomerGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroups]
GO

Create Procedure [sal].[uspGetCrudCustomerGroupsDetail] 
(
	@GroupID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select GroupID,GroupName,EntityID,EntityName,Include,Exclude
			From [sal].[ufnGetCustomerGroupsDetail](@GroupID)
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

Create Procedure [sal].[uspUpdCrudCustomerGroupsDetail]
(
	@EntityID int,
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [sal].[CustomerGroupsDetail] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (GroupID int,GroupName varchar(30),EntityID int) x
					On a.Groupid=x.GroupID
						and a.GroupName=x.GroupName
						and a.EntityID=x.EntityID
				Where a.GroupID=@EntityID
					and x.EntityID is null

			Update [sal].[CustomerGroupsDetail]
				Set Include=case when x.Include='True' then 1
						when x.Exclude='True' then 0 end,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[CustomerGroupsDetail] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GroupID int,GroupName varchar(30),
						EntityID int,Include varchar(5),Exclude varchar(5)) x
				Where a.GroupID=x.GroupID
					and a.GroupName=x.GroupName
					and a.EntityID=x.EntityID

			Insert Into [sal].[CustomerGroupsDetail]
				(GroupID,GroupName,EntityID,Include,UpdUser)
				Select x.GroupID,x.GroupName,x.EntityID,
					Include=case when x.Include='True' then 1
						when x.Exclude='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (GroupID int,GroupName varchar(30),
						EntityID int,Include varchar(5),Exclude varchar(5)) x
					Left Outer Join [sal].[CustomerGroupsDetail] y On x.GroupID=y.GroupID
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
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspAddCrudCustomerGroups]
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
			Insert Into [sal].[CustomerGroups]
				(Name,Active,UpdUser,CreUser)
				Select Name,Active,@UserLog,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudCustomerGroupsDetail] @XmlPathGroupsDetail,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspUpdCrudCustomerGroups]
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
			Update [sal].[CustomerGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[CustomerGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GroupID int,Name char(30),Active bit) x
				Where a.GroupID=x.GroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select GroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (GroupID int))
			Exec [sal].[uspUpdCrudCustomerGroupsDetail] @XmlPathGroupsDetail,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspDelCrudCustomerGroups] 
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
		Delete From [sal].[CustomerGroups]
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

Create Procedure [sal].[uspGetCrudCustomerGroups] 
(
		@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[CustomerGroups]'
		Set @Columns='GroupID,name,active,,upduser,upddate,creuser,credate' 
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
