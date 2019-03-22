IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudSubAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudSubAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudSubAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudSubAccounts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetSubAccounts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetSubAccounts]
GO

Create Procedure [sal].[uspGetSubAccounts] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Select a.CustomerID,a.CustPayID,a.IsDefault,a.OrdNum,
			CustPayName=isnull(b.Name,''),CityName=isnull(b.CityName,''),
			ProvinceID=isnull(b.ProvinceID,'')
			From [sal].[SubAccounts] a
			Left Outer Join [sal].[vCustomers] b On a.CustPayID=b.CustomerID
			Where a.CustomerID=@EntityID
		Union
		Select CustomerID=@EntityID,CustPayID=@EntityID,
			IsDefault=1,OrdNum=0,
			CustPayName=a.Name,a.CityName,a.ProvinceID
			From [sal].[vCustomers] a
			Left Outer Join [sal].[SubAccounts] b On b.CustomerID=@EntityID
			Where a.CustomerID=@EntityID and b.CustomerID Is Null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [sal].[uspGetCrudSubAccounts] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.CustPayID,a.IsDefault,a.OrdNum,
			CustPayName=isnull(b.Name,''),CityName=isnull(b.CityName,''),
			ProvinceID=isnull(b.ProvinceID,'')
			From [sal].[SubAccounts] a
			Left Outer Join [sal].[vCustomers] b On a.CustPayID=b.CustomerID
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

Create Procedure [sal].[uspUpdCrudSubAccounts]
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
			Delete From [sal].[SubAccounts]
				Where CustomerID=@EntityID and CustPayID Not in
					(Select CustPayID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (FacTypeID int)) 
			Update [sal].[SubAccounts]
				Set IsDefault=x.IsDefault,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[SubAccounts] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustPayID int,IsDefault bit,OrdNum tinyint) x
				Where a.CustomerID=@EntityID and a.CustPayID=x.CustPayID
			Insert Into [sal].[SubAccounts]
				(CustomerID,CustPayID,IsDefault,OrdNum,UpdUser)
				Select @EntityID,x.CustPayID,x.IsDefault,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,CustPayID int,
						IsDefault bit,OrdNum tinyint) x
					Left Outer Join [sal].[SubAccounts] y On 
						@EntityID=y.CustomerID and x.CustPayID=y.CustPayID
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
