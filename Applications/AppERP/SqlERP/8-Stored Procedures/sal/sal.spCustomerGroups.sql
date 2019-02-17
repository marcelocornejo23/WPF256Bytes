IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupCutT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupCutT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupCutT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupCutT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomerGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomerGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomerGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomerGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomerGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomerGroups]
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

Create Procedure [sal].[uspGetCustomerGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.CustGroupID,a.Name
		From [sal].[CustomerGroups] a
		Left Outer Join [sal].[CustomerGroupUser] b On a.CustGroupID=b.CustGroupID
		Where b.CustGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [sal].[CustomerGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [sal].[CustomerGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.CustGroupID,a.Name
End	
GO

Create Procedure [sal].[uspGetCrudCustomerGroupInvT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.InvTypeID,InvTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupInvT] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupCutT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.CustTypeID,CustTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupCutT] a
		Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupPayT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.PayTypeID,PayTypeName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupPayT] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupProv] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.ProvinceID,ProvinceName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupProv] a
		Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupCity] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.CityID,CityName=isnull(b.Name,''),a.Include
		From [sal].[CustomerGroupCity] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Where a.CustGroupID=@EntityID 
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

Create Procedure [sal].[uspGetCrudCustomerGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CustGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [sal].[CustomerGroupAmoG] b On a.AmountID=b.AmountID
			and b.CustGroupID=@EntityID
		Where a.AmountID In (1,2)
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

Create Procedure [sal].[uspGetCrudCustomerGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [sal].[CustomerGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.CustGroupID=@EntityID 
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


Create Procedure [sal].[uspUpdCrudCustomerGroupInvT]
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
			Delete From [sal].[CustomerGroupInvT]
				Where CustGroupID=@EntityID and InvTypeID Not In
					(Select InvTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (InvTypeID int)) 
			Update [sal].[CustomerGroupInvT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupInvT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.InvTypeID=x.InvTypeID
			Insert Into [sal].[CustomerGroupInvT]
				(CustGroupID,InvTypeID,Include,UpdUser)
				Select @EntityID,x.InvTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupInvT] y On 
						@EntityID=y.CustGroupID 
						and x.InvTypeID=y.InvTypeID
					Where y.CustGroupID Is Null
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

Create Procedure [sal].[uspUpdCrudCustomerGroupCutT]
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
			Delete From [sal].[CustomerGroupCutT]
				Where CustGroupID=@EntityID and CustTypeID Not In
					(Select CustTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CustTypeID int)) 
			Update [sal].[CustomerGroupCutT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupCutT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.CustTypeID=x.CustTypeID
			Insert Into [sal].[CustomerGroupCutT]
				(CustGroupID,CustTypeID,Include,UpdUser)
				Select @EntityID,x.CustTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CustTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupCutT] y On 
						@EntityID=y.CustGroupID 
						and x.CustTypeID=y.CustTypeID
					Where y.CustGroupID Is Null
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

Create Procedure [sal].[uspUpdCrudCustomerGroupPayT]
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
			Delete From [sal].[CustomerGroupPayT]
				Where CustGroupID=@EntityID and PayTypeID Not In
					(Select PayTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PayTypeID int)) 
			Update [sal].[CustomerGroupPayT]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupPayT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.PayTypeID=x.PayTypeID
			Insert Into [sal].[CustomerGroupPayT]
				(CustGroupID,PayTypeID,Include,UpdUser)
				Select @EntityID,x.PayTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupPayT] y On 
						@EntityID=y.CustGroupID 
						and x.PayTypeID=y.PayTypeID
					Where y.CustGroupID Is Null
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

Create Procedure [sal].[uspUpdCrudCustomerGroupProv]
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
			Delete From [sal].[CustomerGroupProv]
				Where CustGroupID=@EntityID and ProvinceID Not In
					(Select ProvinceID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (ProvinceID char(2))) 
			Update [sal].[CustomerGroupProv]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupProv] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.ProvinceID=x.ProvinceID
			Insert Into [sal].[CustomerGroupProv]
				(CustGroupID,ProvinceID,Include,UpdUser)
				Select @EntityID,x.ProvinceID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
					Left Outer Join [sal].[CustomerGroupProv] y On 
						@EntityID=y.CustGroupID 
						and x.ProvinceID=y.ProvinceID
					Where y.CustGroupID Is Null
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

Create Procedure [sal].[uspUpdCrudCustomerGroupCity]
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
			Delete From [sal].[CustomerGroupCity]
				Where CustGroupID=@EntityID and CityID Not In
					(Select CityID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CityID int)) 
			Update [sal].[CustomerGroupCity]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupCity] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.CityID=x.CityID
			Insert Into [sal].[CustomerGroupCity]
				(CustGroupID,CityID,Include,UpdUser)
				Select @EntityID,x.CityID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupCity] y On 
						@EntityID=y.CustGroupID 
						and x.CityID=y.CityID
					Where y.CustGroupID Is Null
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

Create Procedure [sal].[uspUpdCrudCustomerGroupAmoG]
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
			Delete From [sal].[CustomerGroupAmoG]
				Where CustGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [sal].[CustomerGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [sal].[CustomerGroupAmoG]
				(CustGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [sal].[CustomerGroupAmoG] y On 
						@EntityID=y.CustGroupID 
						and x.AmountID=y.AmountID
					Where y.CustGroupID Is Null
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

Create Procedure [sal].[uspUpdCrudCustomerGroupUser]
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
			Delete From [sal].[CustomerGroupUser]
				Where CustGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [sal].[CustomerGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [sal].[CustomerGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.CustGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [sal].[CustomerGroupUser]
				(CustGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [sal].[CustomerGroupUser] y On 
						@EntityID=y.CustGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.CustGroupID Is Null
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
	@XmlPathInvTypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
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
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudCustomerGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCutT] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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
	@XmlPathInvTypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathProvinces varchar(100),
	@XmlPathCities varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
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
					With (CustGroupID int,Name char(30),Active bit) x
				Where a.CustGroupID=x.CustGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select CustGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustGroupID int))
			Exec [sal].[uspUpdCrudCustomerGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCutT] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudCustomerGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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
			Where CustGroupID In (Select CustGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustGroupID int))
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
		Set @Columns='CustGroupID,name,active,,upduser,upddate,creuser,credate' 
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