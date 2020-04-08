IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCitiesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCitiesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCitiesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCitiesCust]
GO

Create Procedure [gen].[uspGetCitiesCust]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CityID=isnull(a.CityID,100000),Name=isnull(a.Name,'SIN CLASIFICAR'),
			Items=count(z.CustomerID),
			ProvCode=isnull(a.ProvCode,'')
			From [sal].[vCustomersBase] z
			Left Outer Join [gen].[vCities] a On a.CityID=z.CityID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.CityID,a.Name,
				a.ProvCode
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
Create Procedure [gen].[uspGetCitiesSupp]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CityID=isnull(a.CityID,100000),Name=isnull(a.Name,'SIN CLASIFICAR'),
			Items=count(z.SupplierID),
			ProvCode=isnull(a.ProvCode,'')
			From [pur].[vSuppliersBase] z
			Left Outer Join [gen].[vCities] a On a.CityID=z.CityID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.CityID,a.Name,
				a.ProvCode
			Having count(z.SupplierID)>0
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
	OBJECT_ID(N'[gen].[uspAddCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCities]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCities]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCitiesPostal]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCitiesPostal]
GO

Create Procedure [gen].[uspGetCities]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec gen.uspGetCities '982',1,'marcelo'
--Exec gen.uspGetCities '7130',0,'marcelo'
--Exec gen.uspGetCities 'L',0,'marcelo'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select CityID,Name,ProvCode,ProvinceName,PostalCode,Active
			From [gen].[vCities]
			Where Substring(Name,1,len(@SearchText))=@SearchText
				and Enabled=1
		Else
			If @SearchByID=1
				Select CityID,Name,ProvCode,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where Convert(int,@SearchText)=CityID
					and Enabled=1
			Else
				Select CityID,Name,ProvCode,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where len(@SearchText)=4 and
					Substring(PostalCode,1,len(@SearchText))=@SearchText
					and Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [gen].[uspGetCitiesPostal]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec gen.uspGetCities '982',1,'marcelo'
--Exec gen.uspGetCities '7130',0,'marcelo'
--Exec gen.uspGetCities 'L',0,'marcelo'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select CityID,Name,ProvCode,ProvinceName,PostalCode,Active
			From [gen].[vCities]
			Where Substring(Name,1,len(@SearchText))=@SearchText
				and Enabled=1
		Else
			If @SearchByID=1
				Select CityID,Name,ProvCode,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where Convert(int,@SearchText)=CityID
					and Enabled=1
			Else
				Select CityID,Name,ProvCode,ProvinceName,PostalCode,Active
				From [gen].[vCities]
				Where len(@SearchText)=4 and
					Substring(PostalCode,1,len(@SearchText))=@SearchText
					and Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO


Create Procedure [gen].[uspAddCrudCities]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [gen].[Cities]
				(Name,Active,ProvinceID,PostalCode,PostalEnabled,CreUser)
				Select Name,Active,ProvinceID,PostalCode,PostalEnabled,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,ProvinceID int,
						PostalCode varchar(8),PostalEnabled bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [gen].[uspUpdCrudCities]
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
			Update [gen].[Cities]
				Set Name=x.Name,Active=x.Active,
					ProvinceID=x.ProvinceID,PostalCode=x.PostalCode,
					PostalEnabled=x.PostalEnabled,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[Cities] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CityID int,Name char(30),Active bit,
					ProvinceID int,PostalCode varchar(8),
					PostalEnabled bit) x
				Where a.CityID=x.CityID	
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

Create Procedure [gen].[uspDelCrudCities] 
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
		Delete From [gen].[Cities]
			Where CityID In (Select CityID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CityID int))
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

Create Procedure [gen].[uspActCrudCities] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [gen].[Cities] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [gen].[Cities]
			Where CityID In (Select CityID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CityID int))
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

Create Procedure [gen].[uspGetCrudCities] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[vCities]'
		Set @Columns='CityID,name,active,enabled,
			provinceid,provcode,provincename,postalenabled,
			postalcode,upduser,upddate,creuser,credate' 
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
