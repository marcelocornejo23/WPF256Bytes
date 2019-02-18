IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsMenuUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsMenuUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsMenuUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsMenuUsers]
GO

Create Procedure [dbo].[uspGetRegsMenuUsers] 
	(
		@UserGroupID tinyint,@UserID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		If @UserID<>0
			Select b.PadID,PadName=c.name,PadOrdNum=c.OrdNum,
				a.MenuID,MenuName=b.Header,b.OrdNum,
				a.UserID,UserGroupID=0,
				IsShortCut=case when d.MenuID is null then 0 else 1 end,
				OrderUs=case when d.MenuID is null then 0 else d.OrdNum end,
				IsOpen=isnull(d.IsOpen,0)
				From [dbo].[Permissions] a
				Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
				Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
				Left Outer Join [dbo].[MenuUsers] d On a.MenuID=d.MenuID
					and a.UserID=d.UserID and d.UserGroupID=0
				Where a.UserID=@UserID
		Else
			Begin
				If @UserGroupID=0
					Select a.PadID,PadName=b.Name,PadOrdNum=b.OrdNum,
						a.MenuID,MenuName=a.Header,a.OrdNum,
						UserID=0,c.UserGroupID,
						IsShortCut=case when c.MenuID is null then 0 else 1 end,
						OrderUs=case when c.MenuID is null then 0 else c.OrdNum end,
						IsOpen=isnull(c.IsOpen,0)
						From [dbo].[Menu] a
						Left Outer Join [dbo].[PadMenu] b On a.PadID=a.PadID
						Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
							and c.UserGroupID=0
				Else
					Select a.PadID,PadName=b.Name,PadOrdNum=b.OrdNum,
						a.MenuID,MenuName=a.Header,a.OrdNum,
						UserID=0,c.UserGroupID,
						IsShortCut=case when c.MenuID is null then 0 else 1 end,
						OrderUs=case when c.MenuID is null then 0 else c.OrdNum end,
						IsOpen=isnull(c.IsOpen,0)
						From [dbo].[Menu] a
						Left Outer Join [dbo].[PadMenu] b On a.PadID=a.PadID
						Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
							and c.UserGroupID=@UserGroupID
			End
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

Create Procedure [dbo].[uspUpdRegsMenuUsers]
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
			Delete From [dbo].[MenuUsers]
				Where Right('00'+Convert(varchar(2),UserGroupID),2)+Right('0000'+Convert(varchar(4),UserID),4) in 
				(Select Right('00'+Convert(varchar(2),UserGroupID),2)+Right('0000'+Convert(varchar(4),UserID),4)
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserID int))
			Insert Into [dbo].[MenuUsers]
				(UserGroupID,UserID,MenuID,OrdNum,IsOpen)
				Select UserGroupID,UserID,MenuID,OrderUs,IsOpen
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserID int,MenuID int,OrderUs int,IsOpen bit)
					Where OrderUs<>0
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
