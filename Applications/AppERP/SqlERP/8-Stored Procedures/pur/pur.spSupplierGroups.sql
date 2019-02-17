IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupInvT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupInvT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupSupT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupSupT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupSupT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupSupT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupPayT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupPayT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupProv]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupProv]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSupplierGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSupplierGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSupplierGroups]
GO

Create Procedure [pur].[uspGetSupplierGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.SuppGroupID,a.Name
		From [pur].[SupplierGroups] a
		Left Outer Join [pur].[SupplierGroupUser] b On a.SuppGroupID=b.SuppGroupID
		Where b.SuppGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pur].[SupplierGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pur].[SupplierGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.SuppGroupID,a.Name
End	
GO

Create Procedure [pur].[uspGetCrudSupplierGroupInvT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.InvTypeID,InvTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupInvT] a
		Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupSupT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.SuppTypeID,SupTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupSupT] a
		Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupPayT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.PayTypeID,PayTypeName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupPayT] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupProv] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.ProvinceID,ProvinceName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupProv] a
		Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupCity] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.CityID,CityName=isnull(b.Name,''),a.Include
		From [pur].[SupplierGroupCity] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Where a.SuppGroupID=@EntityID 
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

Create Procedure [pur].[uspGetCrudSupplierGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select SuppGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [pur].[SupplierGroupAmoG] b On a.AmountID=b.AmountID
			and b.SuppGroupID=@EntityID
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

Create Procedure [pur].[uspGetCrudSupplierGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SuppGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [pur].[SupplierGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.SuppGroupID=@EntityID 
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


Create Procedure [pur].[uspUpdCrudSupplierGroupInvT]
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
			Delete From [pur].[SupplierGroupInvT]
				Where SuppGroupID=@EntityID and InvTypeID Not In
					(Select InvTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (InvTypeID int)) 
			Update [pur].[SupplierGroupInvT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupInvT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.InvTypeID=x.InvTypeID
			Insert Into [pur].[SupplierGroupInvT]
				(SuppGroupID,InvTypeID,Include,UpdUser)
				Select @EntityID,x.InvTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupInvT] y On 
						@EntityID=y.SuppGroupID 
						and x.InvTypeID=y.InvTypeID
					Where y.SuppGroupID Is Null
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

Create Procedure [pur].[uspUpdCrudSupplierGroupSupT]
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
			Delete From [pur].[SupplierGroupSupT]
				Where SuppGroupID=@EntityID and SuppTypeID Not In
					(Select SuppTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (SuppTypeID int)) 
			Update [pur].[SupplierGroupSupT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupSupT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.SuppTypeID=x.SuppTypeID
			Insert Into [pur].[SupplierGroupSupT]
				(SuppGroupID,SuppTypeID,Include,UpdUser)
				Select @EntityID,x.SuppTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (SuppTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupSupT] y On 
						@EntityID=y.SuppGroupID 
						and x.SuppTypeID=y.SuppTypeID
					Where y.SuppGroupID Is Null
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

Create Procedure [pur].[uspUpdCrudSupplierGroupPayT]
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
			Delete From [pur].[SupplierGroupPayT]
				Where SuppGroupID=@EntityID and PayTypeID Not In
					(Select PayTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PayTypeID int)) 
			Update [pur].[SupplierGroupPayT]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupPayT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.PayTypeID=x.PayTypeID
			Insert Into [pur].[SupplierGroupPayT]
				(SuppGroupID,PayTypeID,Include,UpdUser)
				Select @EntityID,x.PayTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PayTypeID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupPayT] y On 
						@EntityID=y.SuppGroupID 
						and x.PayTypeID=y.PayTypeID
					Where y.SuppGroupID Is Null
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

Create Procedure [pur].[uspUpdCrudSupplierGroupProv]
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
			Delete From [pur].[SupplierGroupProv]
				Where SuppGroupID=@EntityID and ProvinceID Not In
					(Select ProvinceID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (ProvinceID char(2))) 
			Update [pur].[SupplierGroupProv]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupProv] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.ProvinceID=x.ProvinceID
			Insert Into [pur].[SupplierGroupProv]
				(SuppGroupID,ProvinceID,Include,UpdUser)
				Select @EntityID,x.ProvinceID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),Include bit) x
					Left Outer Join [pur].[SupplierGroupProv] y On 
						@EntityID=y.SuppGroupID 
						and x.ProvinceID=y.ProvinceID
					Where y.SuppGroupID Is Null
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

Create Procedure [pur].[uspUpdCrudSupplierGroupCity]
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
			Delete From [pur].[SupplierGroupCity]
				Where SuppGroupID=@EntityID and CityID Not In
					(Select CityID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CityID int)) 
			Update [pur].[SupplierGroupCity]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupCity] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.CityID=x.CityID
			Insert Into [pur].[SupplierGroupCity]
				(SuppGroupID,CityID,Include,UpdUser)
				Select @EntityID,x.CityID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupCity] y On 
						@EntityID=y.SuppGroupID 
						and x.CityID=y.CityID
					Where y.SuppGroupID Is Null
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

Create Procedure [pur].[uspUpdCrudSupplierGroupAmoG]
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
			Delete From [pur].[SupplierGroupAmoG]
				Where SuppGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [pur].[SupplierGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [pur].[SupplierGroupAmoG]
				(SuppGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [pur].[SupplierGroupAmoG] y On 
						@EntityID=y.SuppGroupID 
						and x.AmountID=y.AmountID
					Where y.SuppGroupID Is Null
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

Create Procedure [pur].[uspUpdCrudSupplierGroupUser]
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
			Delete From [pur].[SupplierGroupUser]
				Where SuppGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [pur].[SupplierGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [pur].[SupplierGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.SuppGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [pur].[SupplierGroupUser]
				(SuppGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [pur].[SupplierGroupUser] y On 
						@EntityID=y.SuppGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.SuppGroupID Is Null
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


Create Procedure [pur].[uspAddCrudSupplierGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathSupplierTypes varchar(100),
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
			Insert Into [pur].[SupplierGroups]
				(Name,Active,UpdUser,CreUser)
				Select Name,Active,@UserLog,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSupplierGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupSupT] @XmlPathSupplierTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspUpdCrudSupplierGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathInvTypes varchar(100),
	@XmlPathSupplierTypes varchar(100),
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
			Update [pur].[SupplierGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[SupplierGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppGroupID int,Name char(30),Active bit) x
				Where a.SuppGroupID=x.SuppGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select SuppGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (SuppGroupID int))
			Exec [pur].[uspUpdCrudSupplierGroupInvT] @XmlPathInvTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupSupT] @XmlPathSupplierTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupPayT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupProv] @XmlPathProvinces,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupCity] @XmlPathCities,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudSupplierGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspDelCrudSupplierGroups] 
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
			Where SuppGroupID In (Select SuppGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SuppGroupID int))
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

Create Procedure [pur].[uspGetCrudSupplierGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[SupplierGroups]'
		Set @Columns='SuppGroupID,name,active,,upduser,upddate,creuser,credate' 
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