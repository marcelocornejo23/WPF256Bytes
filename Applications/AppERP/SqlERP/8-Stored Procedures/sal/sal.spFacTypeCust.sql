IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvTypeCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypeCust]
GO

Create Procedure [sal].[uspGetInvTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.InvTypeID,Name=a.Name,a.Active
				From [sal].[InvTypes] a
		Else
			Select a.CustomerID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.CustomerID=@EntityID
				Group By a.CustomerID,b.InvTypeID,c.Name,c.Active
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

Create Procedure [sal].[uspGetFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.FacTypeID,a.Name,
			    a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,IsDefault=0,OrdNum=0
				From [sal].[FacTypes] a
				Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.CustomerID,a.FacTypeID,Name=isnull(b.Name,''),
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(c.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.CustomerID=@EntityID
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


Create Procedure [sal].[uspGetCrudFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.AccAcrID,AccAcrName=isnull(c.Name,''),
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
			a.IsDefault,a.OrdNum
			From [sal].[FacTypeCust] a
			Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
			Where a.CustomerID=@EntityID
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

Create Procedure [sal].[uspUpdCrudFacTypeCust]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Delete From [sal].[FacTypeCust]
				Where CustomerID=@EntityID and FacTypeID Not in
					(Select FacTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int)) 
			Update [sal].[FacTypeCust]
				Set Active=x.Active,IsDefault=x.IsDefault,AccAcrID=x.AccAcrID,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[FacTypeCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),OrdNum tinyint) x
				Where a.CustomerID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [sal].[FacTypeCust]
				(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Active,x.IsDefault,
					isnull(x.AccAcrID,''),x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,FacTypeID int,Active bit,IsDefault bit,
						AccAcrID char(7),OrdNum tinyint) x
					Left Outer Join [sal].[FacTypeCust] y On 
						@EntityID=y.CustomerID and x.FacTypeID=y.FacTypeID
					Where y.CustomerID Is Null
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
