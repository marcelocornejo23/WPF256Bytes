IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudLogAgentSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudLogAgentSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudLogAgentSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudLogAgentSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetLogAgentSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetLogAgentSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetLogAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsLogAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsLogAgents]
GO

Create Or Alter Procedure [pur].[uspGetLogAgents]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetLogAgents '',0,'marcelo'
--Exec pur.uspGetLogAgents 'L',0,'marcelo'
--Exec pur.uspGetLogAgents '443',0,'marcelo'
--Exec pur.uspGetLogAgents '30589508072',0,'marcelo'
--Exec pur.uspGetLogAgents '7795355000005',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select LogAgentID,LogAgentName,CityID,CityName,ProvCode,
				Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
				Address,AddressNote,
				PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
				From [pur].[vLogAgents]
				Where @SearchText='' 
					OR Substring(LogAgentName,1,len(@SearchText))=@SearchText
		Else
			Begin
				If Len(@SearchText)<6
					Select LogAgentID,LogAgentName,CityID,CityName,ProvCode,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [pur].[vLogAgents]
						Where Convert(int,@SearchText)=LogAgentID
				Else
					Select LogAgentID,LogAgentName,CityID,CityName,ProvCode,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [pur].[vLogAgents]
						Where ((Len(@SearchText)=11 and Cuit=@SearchText))
							or ((Len(@SearchText)=13 and Gln=@SearchText))
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Or Alter Procedure [pur].[uspGetLogAgentSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.LogAgentID,a.LogAgentName,a.Gln,
				a.ATypeID,a.ATypeName,a.GlnActive,
				a.Active,OrdNum=0,a.Address,
				CityID=isnull(a.CityID,0),
				PostalCode=isnull(a.PostalCode,''),
				CityName=isnull(a.CityName,''),
				ProvCode=isnull(a.ProvCode,''),
				ProvinceName=isnull(a.ProvinceName,''),
				CityPostalCode=isnull(a.CityPostalCode,''),a.Vacations
				From [pur].[vLogAgents] a
		Else
			Select a.SupplierID,a.LogAgentID,
				LogAgentName=isnull(b.LogAgentName,''),
				b.Gln,b.ATypeID,b.ATypeName,b.GlnActive,
				a.Active,a.OrdNum,Address=isnull(b.Address,''),
				CityID=isnull(b.CityID,0),
				PostalCode=isnull(b.PostalCode,''),
				CityName=isnull(b.CityName,''),
				ProvCode=isnull(b.ProvCode,''),
				ProvinceName=isnull(b.ProvinceName,''),
				CityPostalCode=isnull(b.CityPostalCode,''),b.Vacations
				From [pur].[LogAgentSupp] a
				Left Outer Join [pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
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

Create Or Alter Procedure [pur].[uspGetCrudLogAgentSupp] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.LogAgentID,LogAgentName=isnull(b.LogAgentName,''),
			City=case when b.cityname is null then '' 
				else b.ProvCode+' '+rtrim(b.CityName) end,
			Gln=isnull(b.Gln,''),a.Active,a.OrdNum
			From [pur].[LogAgentSupp] a
			Left Outer Join [pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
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

Create Or Alter Procedure [pur].[uspUpdCrudLogAgentSupp]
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
			Delete From [pur].[LogAgentSupp]
				Where SupplierID=@EntityID and LogAgentID Not in
					(Select LogAgentID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LogAgentID int)) 
			Update [pur].[LogAgentSupp]
				Set Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[LogAgentSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LogAgentID int,Active bit,OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.LogAgentID=x.LogAgentID
			Insert Into [pur].[LogAgentSupp]
				(SupplierID,LogAgentID,Active,OrdNum,UpdUser)
				Select @EntityID,x.LogAgentID,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,LogAgentID int,Active bit,
						OrdNum tinyint) x
					Left Outer Join [pur].[LogAgentSupp] y On 
						@EntityID=y.SupplierID and x.LogAgentID=y.LogAgentID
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsLogAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsLogAgents]
GO

Create Or Alter Procedure [pur].[uspGetDocsLogAgents] 
(
		@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(700),@Sql varchar(1000)
		Set @Source='[pur].[vLogAgents]'
		Set @Columns='LogAgentID,LogAgentName,active,enabled,cuit,ivaid,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provcode,provincename,
			vacations,atypeid,atypename,gln,glnactive' 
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

Create Or Alter Procedure [pur].[uspUpdDocsLogAgents]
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
			Update [pur].[Suppliers]
				Set Name=x.Name,Active=x.Active,
					Cuit=x.Cuit,IvaID=x.IvaID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LogAgentID int,Name varchar(50),
						Active bit,Cuit char(11),IvaID tinyint,
						AddressStreet varchar(80),
						AddressNumber varchar(10),
						AddressFloor tinyint,
						AddressNote varchar(200),CityID int,
						PostalCode char(8),
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.SupplierID=x.LogAgentID	
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
