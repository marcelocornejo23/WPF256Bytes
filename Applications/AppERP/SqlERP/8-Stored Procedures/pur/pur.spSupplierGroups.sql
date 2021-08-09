Create or Alter Procedure [pur].[uspGetSupplierGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.GroupID,a.Name,a.GroupTypeName
			From [pur].[vSupplierGroups] a
			Where a.GroupID not in 
				(Select GroupID From [pur].[SupplierGroupsUserAccess] Where UserName=@UserLog and UnLocked=0)
			and a.Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [pur].[uspGetCrudSupplierGroupsDetail] 
(
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select GroupName,EntityID,EntityName,Include,Exclude,OrdNum
			From [pur].[ufnGetSupplierGroupsDetail](@EntityID)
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

Create or Alter Procedure [pur].[uspUpdCrudSupplierGroupsDetail]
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
			Delete a From [pur].[SupplierGroupsDetail] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (GroupName varchar(30),EntityID int) x
					On a.Groupid=@EntityID
						and a.GroupName=x.GroupName
						and a.EntityID=x.EntityID
				Where a.GroupID=@EntityID
					and x.EntityID is null

			Update [pur].[SupplierGroupsDetail]
				Set Include=case when x.Include='True' then 1
						when x.Exclude='True' then 0 end,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierGroupsDetail] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GroupName varchar(30),EntityID int,
						Include varchar(5),Exclude varchar(5)) x
				Where a.GroupID=@EntityID
					and a.GroupName=x.GroupName
					and a.EntityID=x.EntityID

			Insert Into [pur].[SupplierGroupsDetail]
				(GroupID,GroupName,EntityID,Include,UpdUser)
				Select @EntityID,x.GroupName,x.EntityID,
					Include=case when x.Include='True' then 1
						when x.Exclude='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (GroupName varchar(30),EntityID int,
						Include varchar(5),Exclude varchar(5)) x
					Left Outer Join [pur].[SupplierGroupsDetail] y On y.GroupID=@EntityID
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

Create or Alter Procedure [pur].[uspAddCrudSupplierGroups]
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
			Insert Into [pur].[SupplierGroups]
				(GroupTypeID,Name,Active,UpdUser,CreUser)
				Select GroupTypeID,Name,Active,@UserLog,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (GroupTypeID int,Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSupplierGroupsDetail] @XmlPathGroupsDetail,@XmlEntity,@EntityID,@UserLog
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

Create or Alter Procedure [pur].[uspUpdCrudSupplierGroups]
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
			Update [pur].[SupplierGroups]
				Set GroupTypeID=x.GroupTypeID,
					Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (GroupID int,GroupTypeID int,Name char(30),Active bit) x
				Where a.GroupID=x.GroupID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select GroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (GroupID int))
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSupplierGroupsDetail] @XmlPathGroupsDetail,@XmlEntity,@EntityID,@UserLog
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

Create or Alter Procedure [pur].[uspDelCrudSupplierGroups] 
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
		Delete From [pur].[SupplierGroups]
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

Create or Alter Procedure [pur].[uspActCrudSupplierGroups] 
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
		Update [pur].[SupplierGroups]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[SupplierGroups]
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

Create or Alter Procedure [pur].[uspGetCrudSupplierGroups] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vSupplierGroups]'
		Set @Columns='GroupID,GroupTypeID,name,GroupTypeName,
			active,enabled,upduser,upddate,creuser,credate' 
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
