IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsUserGroupAdmins]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsUserGroupAdmins]
GO
Create Procedure [dbo].[uspGetRegsUserGroupAdmins] 
(
	@UserID int,@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetRegsUserGroupAdmins] 1,'MARCELO.CORNEJO'
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Select UserID=@UserID,a.UserGroupID,UserGroupName=a.Name,
			Active=case when b.UserGroupID is null then 0 else 1 end
			From [dbo].[UserGroups] a
			Left Outer Join [dbo].[UserGroupAdmins] b On b.UserID=@UserID
				and a.UserGroupID=b.UserGroupID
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsUserGroupAdmins]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsUserGroupAdmins]
GO

Create Procedure [dbo].[uspUpdRegsUserGroupAdmins]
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
			Delete [dbo].[UserGroupAdmins] Where UserID=
				(Select Top 1 UserID 
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int))

			Insert Into [dbo].[UserGroupAdmins]
				(UserID,UserGroupID)
				Select x.UserID,x.UserGroupID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,UserGroupID int,Active bit) x
					Where x.Active=1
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
