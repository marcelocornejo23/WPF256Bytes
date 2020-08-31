IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAccountsManagersCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAccountsManagersCust]
GO

Create Or Alter Procedure [sal].[uspGetAccountsManagersCust]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select AManagerID=isnull(a.AManagerID,100),Name=isnull(a.Name,'SIN CLASIFICAR'),
			Items=count(z.CustomerID)
			From [sal].[vCustomersBase] z 
			Left Outer Join [sal].[vAccountsManagers] a On a.AManagerID=z.AManagerID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.AManagerID,a.Name
			Having count(z.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAccountsManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAccountsManagers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountsManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountsManagers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsAccountsManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsAccountsManagers]
GO

Create Or Alter Procedure [sal].[uspGetAccountsManagers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.UserID,b.UserName,a.Active
			From [sal].[AccountsManagers] a
			Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
			Where b.Enabled=1
				and b.UserID Not In (Select UserID From [sal].[ufnGetUserSManRestrictions](@UserLog))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetRegsAccountsManagers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
	Select a.UserID,b.UserName,a.Active
		From [sal].[AccountsManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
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

Create Or Alter Procedure [sal].[uspUpdRegsAccountsManagers]
(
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
			Delete From [sal].[AccountsManagers] Where UserID Not In
				(Select UserID From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int))
			Update [sal].[AccountsManagers]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AccountsManagers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
				Where a.UserID=x.UserID
			Insert Into [sal].[AccountsManagers]
				(UserID,Active,UpdUser)
				Select x.UserID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
					Left Outer Join [sal].[AccountsManagers] y On x.UserID=y.UserID
					Where y.UserID Is Null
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
