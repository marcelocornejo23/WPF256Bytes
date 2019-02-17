IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupLabo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupLabo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupLabo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupLabo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupDrug]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupDrug]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupDrug]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupDrug]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupProT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupProT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupProT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupProT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupCTem]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupCTem]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupCTem]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupCTem]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProductGroups]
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

Create Procedure [pro].[uspGetProductGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.ProdGroupID,a.Name
		From [pro].[ProductGroups] a
		Left Outer Join [pro].[ProductGroupUser] b On a.ProdGroupID=b.ProdGroupID
		Where b.ProdGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pro].[ProductGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pro].[ProductGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.ProdGroupID,a.Name
End	
GO

Create Procedure [pro].[uspGetCrudProductGroupLabo] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupLabo] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Where a.ProdGroupID=@EntityID 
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

Create Procedure [pro].[uspGetCrudProductGroupDrug] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.DrugID,DrugName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupDrug] a
		Left Outer Join [alf].[Drugs] b On a.DrugID=b.DrugID
		Where a.ProdGroupID=@EntityID 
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

Create Procedure [pro].[uspGetCrudProductGroupProT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.PTypeID,PTypeName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupProT] a
		Left Outer Join [pro].[ProductTypes] b On a.PTypeID=b.PTypeID
		Where a.ProdGroupID=@EntityID 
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

Create Procedure [pro].[uspGetCrudProductGroupCTem] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.CTempID,CTempName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupCTem] a
		Left Outer Join [pro].[ConservationTemps] b On a.CTempID=b.CTempID
		Where a.ProdGroupID=@EntityID 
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


Create Procedure [pro].[uspGetCrudProductGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ProdGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [pro].[ProductGroupAmoG] b On a.AmountID=b.AmountID
			and b.ProdGroupID=@EntityID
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

Create Procedure [pro].[uspGetCrudProductGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [pro].[ProductGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.ProdGroupID=@EntityID 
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


Create Procedure [pro].[uspUpdCrudProductGroupLabo]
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
			Delete From [pro].[ProductGroupLabo]
				Where ProdGroupID=@EntityID and LaboratoryID Not In
					(Select LaboratoryID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LaboratoryID int)) 
			Update [pro].[ProductGroupLabo]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupLabo] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.LaboratoryID=x.LaboratoryID
			Insert Into [pro].[ProductGroupLabo]
				(ProdGroupID,LaboratoryID,Include,UpdUser)
				Select @EntityID,x.LaboratoryID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Include bit) x
					Left Outer Join [pro].[ProductGroupLabo] y On 
						@EntityID=y.ProdGroupID 
						and x.LaboratoryID=y.LaboratoryID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupDrug]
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
			Delete From [pro].[ProductGroupDrug]
				Where ProdGroupID=@EntityID and DrugID Not In
					(Select DrugID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (DrugID int)) 
			Update [pro].[ProductGroupDrug]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupDrug] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.DrugID=x.DrugID
			Insert Into [pro].[ProductGroupDrug]
				(ProdGroupID,DrugID,Include,UpdUser)
				Select @EntityID,x.DrugID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Include bit) x
					Left Outer Join [pro].[ProductGroupDrug] y On 
						@EntityID=y.ProdGroupID 
						and x.DrugID=y.DrugID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupProT]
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
			Delete From [pro].[ProductGroupProT]
				Where ProdGroupID=@EntityID and PTypeID Not In
					(Select PTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PTypeID int)) 
			Update [pro].[ProductGroupProT]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupProT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PTypeID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.PTypeID=x.PTypeID
			Insert Into [pro].[ProductGroupProT]
				(ProdGroupID,PTypeID,Include,UpdUser)
				Select @EntityID,x.PTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PTypeID int,Include bit) x
					Left Outer Join [pro].[ProductGroupProT] y On 
						@EntityID=y.ProdGroupID 
						and x.PTypeID=y.PTypeID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupCTem]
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
			Delete From [pro].[ProductGroupCTem]
				Where ProdGroupID=@EntityID and CTempID Not In
					(Select CTempID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CTempID char(2))) 
			Update [pro].[ProductGroupCTem]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupCTem] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CTempID char(2),Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.CTempID=x.CTempID
			Insert Into [pro].[ProductGroupCTem]
				(ProdGroupID,CTempID,Include,UpdUser)
				Select @EntityID,x.CTempID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CTempID char(2),Include bit) x
					Left Outer Join [pro].[ProductGroupCTem] y On 
						@EntityID=y.ProdGroupID 
						and x.CTempID=y.CTempID
					Where y.ProdGroupID Is Null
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


Create Procedure [pro].[uspUpdCrudProductGroupAmoG]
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
			Delete From [pro].[ProductGroupAmoG]
				Where ProdGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [pro].[ProductGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [pro].[ProductGroupAmoG]
				(ProdGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [pro].[ProductGroupAmoG] y On 
						@EntityID=y.ProdGroupID 
						and x.AmountID=y.AmountID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupUser]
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
			Delete From [pro].[ProductGroupUser]
				Where ProdGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [pro].[ProductGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [pro].[ProductGroupUser]
				(ProdGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [pro].[ProductGroupUser] y On 
						@EntityID=y.ProdGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.ProdGroupID Is Null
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


Create Procedure [pro].[uspAddCrudProductGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathLaboypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathConvervationTemps varchar(100),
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
			Insert Into [pro].[ProductGroups]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pro].[uspUpdCrudProductGroupLabo] @XmlPathLaboypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupDrug] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupProT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupCTem] @XmlPathConvervationTemps,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pro].[uspUpdCrudProductGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathLaboypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathConvervationTemps varchar(100),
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
			Update [pro].[ProductGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProdGroupID int,Name char(30),Active bit) x
				Where a.ProdGroupID=x.ProdGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select ProdGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (ProdGroupID int))
			Exec [pro].[uspUpdCrudProductGroupLabo] @XmlPathLaboypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupDrug] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupProT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupCTem] @XmlPathConvervationTemps,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pro].[uspDelCrudProductGroups] 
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
			Where ProdGroupID In (Select ProdGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProdGroupID int))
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

Create Procedure [pro].[uspGetCrudProductGroups] 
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
		Set @Columns='ProdGroupID,name,active,,upduser,upddate,creuser,credate' 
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