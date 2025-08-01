IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[doc].[uspUpdDocLinks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [doc].[uspUpdDocLinks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[doc].[uspDelDocLinks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [doc].[uspDelDocLinks]
GO

Create Procedure [doc].[uspUpdDocLinks]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [doc].[DocLinks]
				Set	Name=x.Name,
					Header=case when x.DocTypeName=x.Header 
						then '' else x.Header end,
					DocTypeID=x.DocTypeID,
					UserGroupID=x.UserGroupID,
					UserProfileID=x.UserProfileID,
					UserLevelID=x.UserLevelID,
					OrdNum=x.OrdNum,UrlAddress=x.UrlAddress,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [doc].[DocLinks] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LinkID varchar(100),DataSource varchar(50),
						DataID int,FieldName varchar(20),
						UserGroupID int,UserProfileID int,
						UserLevelID int,DocTypeName varchar(50),
						Name varchar(50),Header varchar(50),
						DocTypeID int,OrdNum int,ExpDate date,
						UrlAddress varchar(250),
						UrlIniLink varchar(250)) x
				Where a.LinkID=x.LinkID	
					and a.DataSource=x.DataSource
					and a.DataID=x.DataID
					and a.FieldName=x.FieldName
					and a.UrlAddress=x.UrlIniLink
			Insert Into [doc].[DocLinks]
				(LinkID,DataSource,DataID,FieldName,
					Name,Header,DocTypeID,UserGroupID,
					UserProfileID,UserLevelID,
					OrdNum,UrlAddress,ExpDate,CreUser)
				Select x.LinkID,x.DataSource,x.DataID,
					x.FieldName,x.Name,
					Header=case when x.DocTypeName=x.Header 
						then '' else x.Header end,
					x.DocTypeID,x.UserGroupID,
					x.UserProfileID,x.UserLevelID,
					x.OrdNum,x.UrlAddress,x.ExpDate,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
					With (LinkID varchar(100),DataSource varchar(50),
						DataID int,FieldName varchar(20),
						UserGroupID int,UserProfileID int,
						UserLevelID int,DocTypeName varchar(50),
						Name varchar(50),Header varchar(50),
						DocTypeID int,OrdNum int,ExpDate date,
						UrlAddress varchar(250),
						UrlIniLink varchar(250)) x
				Left Outer Join [doc].[DocLinks] y On x.LinkID=y.LinkID
					and x.DataSource=y.DataSource
					and x.DataID=y.DataID
					and x.FieldName=y.FieldName
					and x.UrlIniLink=y.UrlAddress
				Where y.LinkID is null
			Set @Flag=@@Rowcount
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

Create Procedure [doc].[uspDelDocLinks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [doc].[DocLinks] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (LinkID varchar(100),DataSource varchar(50),
						DataID int,FieldName varchar(20),
						UrlIniLink varchar(250)) b
					On a.LinkID=b.LinkID 
						and a.DataSource=b.DataSource
						and a.DataID=b.DataID
						and a.FieldName=b.FieldName
						and a.UrlAddress=b.UrlIniLink
				Where a.LinkID=b.LinkID 
					and a.DataSource=b.DataSource
					and a.DataID=b.DataID
					and a.FieldName=b.FieldName
					and a.UrlAddress=b.UrlIniLink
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[doc].[uspGetDatLinks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [doc].[uspGetDatLinks]
GO
Create Procedure [doc].[uspGetDatLinks]
(
	@LinkID varchar(100),@DataID int,
	@UserGroupID int,@UserProfileID int,@UserLevelID int,
	@UserLog varchar(20)
)
--Exec [doc].[uspGetDatLinks] 'AppDRO_ucCrud_cnCrudCustomers',111,0,0,0,'MC'
--Exec [doc].[uspGetDatLinks] 'AppDRO_ucCrud_cnCrudCustomers',12,0,0,0,'MC'
As
Begin
	Begin Try
		Select a.LinkID,a.DataSource,a.DataID,a.FieldName,a.Name,
			Header=case when isnull(a.Header,'')='' 
				then b.Name else a.Header end,
			a.UrlAddress,a.OrdNum,a.ExpDate,
			UrlNewLink=d.UrlAddress,
			a.DocTypeID,DocTypeName=b.Name,
			b.DocGroupID,DocGroupName=c.Name,c.Duplicate,
			a.UserGroupID,a.UserProfileID,a.UserLevelID
			From [doc].[DocLinks] a
			Left Outer Join [doc].[DocTypes] b On a.DocTypeID=b.DocTypeID
			Left Outer Join [doc].[DocGroups] c On b.DocGroupID=c.DocGroupID
			Left Outer Join [doc].[DocLinks] d On d.DocTypeID=1 and d.LinkID=''
			Where a.LinkID=@LinkID and a.DataID=@DataID 
				--and (a.UserGroupID=0 or a.UserGroupID=@UserGroupID)
				--and (a.UserProfileID=0 or a.UserProfileID=@UserProfileID)
				--and (a.UserLevelID=0 or a.UserLevelid=@UserLevelID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[doc].[uspGetDocLinks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [doc].[uspGetDocLinks]
GO
Create Procedure [doc].[uspGetDocLinks]
(
	@LinkID varchar(100),
	@UserLog varchar(20)
)
--Exec [doc].[uspGetDocLinks] 'AppERP_ucDocs_cnDocsSInvDocs','MC' 
--Exec [doc].[uspGetDocLinks] 'AppERP_ucDocs_cnDocsPInvDocs','MC' 
--Exec [doc].[uspGetDocLinks] 'AppERP_ucCrud_cnCrudCustomers','MC'
As
Begin
	Begin Try
		Declare @LinkApp varchar(10)
		Set @LinkApp=substring(@LinkID,charindex('_',@LinkID)+1,
			charindex('_',@LinkID, charindex('_',@LinkID)+1)-
			charindex('_',@LinkID)-1)
		Select a.DocGroupID,DocGroupName=a.Name,a.Duplicate,
			b.DocTypeID,DocTypeName=b.Name,
			LinkID=case when c.LinkID is not null then c.LinkID
				when b.DocTypeID=1 then @LinkApp else @LinkID end,
			DataSource=isnull(c.DataSource,''),
			DataID=isnull(c.DataID,0),
			FieldName=isnull(c.FieldName,''),
			Name=isnull(c.Name,''),
			Header=case when isnull(c.Header,'')='' 
				then b.Name else c.Header end,
			UserGroupID=isnull(c.UserGroupID,0),
			UserProfileID=isnull(c.UserProfileID,0),
			UserLevelID=isnull(c.UserLevelID,a.UserLevelID),
			OrdNum=isnull(c.OrdNum,b.OrdNum),
			UrlAddress=isnull(c.UrlAddress,''),
			ExpDate=c.ExpDate,
			UrlNewLink=d.UrlAddress
			From [doc].[DocGroups] a
			Left Outer Join [doc].[DocTypes] b On a.DocGroupID=b.DocGroupID
				and b.Active=1
			Left Outer Join [doc].[DocLinks] c On a.DocGroupID=b.DocGroupID
				and b.DocTypeID=c.DocTypeID 
				and case when b.DocTypeID=1 then @LinkApp else @LinkID end=c.LinkID
				and c.LinkID<>'' and c.DataID=0
			Left Outer Join [doc].[DocLinks] d On d.DocTypeID=1 and d.LinkID=''
			Where a.Active=1 
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[doc].[uspGetAppLinks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [doc].[uspGetAppLinks]
GO
Create Procedure [doc].[uspGetAppLinks]
(
	@LinkID varchar(100),
	@UserLog varchar(20)
)
--Exec [doc].[uspGetAppLinks] 'AppWPF','MC' 
As
Begin
	Begin Try
		Select a.DocGroupID,DocGroupName=a.Name,a.Duplicate,
			b.DocTypeID,DocTypeName=b.Name,
			LinkID=@LinkID,
			DataSource=isnull(c.DataSource,''),
			DataID=isnull(c.DataID,0),
			FieldName=isnull(c.FieldName,''),
			Name=isnull(c.Name,''),
			Header=case when isnull(c.Header,'')='' 
				then b.Name else c.Header end,
			UserGroupID=isnull(c.UserGroupID,0),
			UserProfileID=0,
			UserLevelID=0,
			OrdNum=0,
			UrlAddress=isnull(c.UrlAddress,''),
			ExpDate=c.ExpDate,
			UrlNewLink=d.UrlAddress
			From [doc].[DocGroups] a
			Left Outer Join [doc].[DocTypes] b On a.DocGroupID=b.DocGroupID
				and b.Active=1
			Left Outer Join [doc].[DocLinks] c On a.DocGroupID=b.DocGroupID
				and b.DocTypeID=c.DocTypeID 
				and @LinkID=c.LinkID
				and c.LinkID<>'' and c.DataID=0
			Left Outer Join [doc].[DocLinks] d On d.DocTypeID=1 and d.LinkID=''
			Where a.DocGroupID=1 and b.DocTypeID=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
