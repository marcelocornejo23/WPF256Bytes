IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvTypeSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypeSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypeSupp]	
GO

Create Procedure [pur].[uspGetInvTypeSupp] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.InvTypeID,a.Name,a.Active
				From [pur].[InvTypes] a
		Else
			Select a.SupplierID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.SupplierID=@EntityID
				Group By a.SupplierID,b.InvTypeID,c.Name,c.Active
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

Create Procedure [pur].[uspGetFacTypeSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.FacTypeID,a.Name,
				a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',GciaTypeID=0,GciaTypeName='',
				a.Active,IsDefault=0,OrdNum=0
				From [pur].[FacTypes] a
				Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.SupplierID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(b.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				GciaTypeID=case when a.GciaTypeID=0 then e.GciaTypeID else a.GciaTypeID end,
				GciaTypeName=isnull(f.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum
				From [pur].[FacTypeSupp] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Left Outer Join [pur].[Suppliers] e On e.SupplierID=@EntityID
				Left Outer Join [acc].[GciasRegimenes] f 
					On case when a.GciaTypeID=0 then e.GciaTypeID else a.GciaTypeID end=f.GciaTypeID
				Where a.SupplierID=@EntityID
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

Create Procedure [pur].[uspGetCrudFacTypeSupp] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.AccAcrID,AccAcrName=isnull(c.Name,''),
			GciaTypeID=case when a.GciaTypeID=0 then e.GciaTypeID else a.GciaTypeID end,
			GciaTypeName=isnull(f.Name,''),
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
			a.IsDefault,a.OrdNum
			From [pur].[FacTypeSupp] a
			Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
				Left Outer Join [pur].[Suppliers] e On e.SupplierID=@EntityID
				Left Outer Join [acc].[GciasRegimenes] f 
					On case when a.GciaTypeID=0 then e.GciaTypeID else a.GciaTypeID end=f.GciaTypeID
			Where a.SupplierID=@EntityID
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

Create Procedure [pur].[uspUpdCrudFacTypeSupp]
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
			Delete From [pur].[FacTypeSupp]
				Where SupplierID=@EntityID and FacTypeID Not in
					(Select FacTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int) )
			Update [pur].[FacTypeSupp]
				Set Active=x.Active,IsDefault=x.IsDefault,
					AccAcrID=x.AccAcrID,GciaTypeID=x.GciaTypeID,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[FacTypeSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),GciaTypeID int,OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [pur].[FacTypeSupp]
				(SupplierID,FacTypeID,Active,IsDefault,AccAcrID,GciaTypeID,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Active,x.IsDefault,
					isnull(x.AccAcrID,''),isnull(x.GciaTypeID,0),isnull(x.OrdNum,0),@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),GciaTypeID int,OrdNum tinyint) x
					Left Outer Join [pur].[FacTypeSupp] y On 
						@EntityID=y.SupplierID and x.FacTypeID=y.FacTypeID
					Where y.SupplierID Is Null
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
