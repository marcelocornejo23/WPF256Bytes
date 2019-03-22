IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSubAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSubAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSubAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSubAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSubAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSubAccounts]
GO

Create Procedure [pur].[uspGetSubAccounts] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Select a.SupplierID,a.SuppPayID,a.IsDefault,a.OrdNum,
			SuppPayName=isnull(b.Name,''),CityName=isnull(b.CityName,''),
			ProvinceID=isnull(b.ProvinceID,'')
			From [pur].[SubAccounts] a
			Left Outer Join [pur].[vSuppliers] b On a.SuppPayID=b.SupplierID
			Where a.SupplierID=@EntityID
		Union
		Select SupplierID=@EntityID,SuppPayID=@EntityID,
			IsDefault=1,OrdNum=0,
			SuppPayName=a.Name,a.CityName,a.ProvinceID
			From [pur].[vSuppliers] a
			Left Outer Join [pur].[SubAccounts] b On b.SupplierID=@EntityID
			Where a.SupplierID=@EntityID and b.SupplierID Is Null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


Create Procedure [pur].[uspGetCrudSubAccounts] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.SuppPayID,a.IsDefault,a.OrdNum,
			SuppPayName=isnull(b.Name,''),CityName=isnull(b.CityName,''),
			ProvinceID=isnull(b.ProvinceID,'')
			From [pur].[SubAccounts] a
			Left Outer Join [pur].[vSuppliers] b On a.SuppPayID=b.SupplierID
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

Create Procedure [pur].[uspUpdCrudSubAccounts]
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
			Delete From [pur].[SubAccounts]
				Where SupplierID=@EntityID and SuppPayID Not in
					(Select SuppPayID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int)) 
			Update [pur].[SubAccounts]
				Set IsDefault=x.IsDefault,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[SubAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SuppPayID int,IsDefault bit,OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.SuppPayID=x.SuppPayID
			Insert Into [pur].[SubAccounts]
				(SupplierID,SuppPayID,IsDefault,OrdNum,UpdUser)
				Select @EntityID,x.SuppPayID,x.IsDefault,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,SuppPayID int,
						IsDefault bit,OrdNum tinyint) x
					Left Outer Join [pur].[SubAccounts] y On 
						@EntityID=y.SupplierID and x.SuppPayID=y.SuppPayID
					Where y.SupplierID Is Null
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

