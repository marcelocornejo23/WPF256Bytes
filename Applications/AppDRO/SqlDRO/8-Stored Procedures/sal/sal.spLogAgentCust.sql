IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudLogAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudLogAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudLogAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudLogAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetLogAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetLogAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetLogAgents]
GO

Create Or Alter Procedure [sal].[uspGetLogAgents]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec sal.uspGetLogAgents '',0,'marcelo'
--Exec sal.uspGetLogAgents 'L',0,'marcelo'
--Exec sal.uspGetLogAgents '111',0,'marcelo'
--Exec sal.uspGetLogAgents '30999058392',0,'marcelo'
--Exec sal.uspGetLogAgents '9991078300011',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select LogAgentID,LogAgentName,CityID,CityName,ProvCode,
				Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
				Address,AddressNote,
				PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
				From [sal].[vLogAgents]
				Where @SearchText='' 
					OR Substring(LogAgentName,1,len(@SearchText))=@SearchText
		Else
			Begin
				If Len(@SearchText)<6
					Select LogAgentID,LogAgentName,CityID,CityName,ProvCode,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [sal].[vLogAgents]
						Where Convert(int,@SearchText)=LogAgentID
				Else
					Select LogAgentID,LogAgentName,CityID,CityName,ProvCode,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [sal].[vLogAgents]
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

Create Or Alter Procedure [sal].[uspGetLogAgentCust] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.LogAgentID,a.LogAgentName,a.Gln,
				a.ATypeID,a.ATypeName,a.GlnActive,
				a.Active,OrdNum=0,a.Address,
				CityID=isnull(a.CityID,0),
				PostalCode=isnull(a.PostalCode,''),
				CityName=isnull(a.CityName,''),
				ProvCode=isnull(a.ProvCode,''),
				ProvinceName=isnull(a.ProvinceName,''),
				CityPostalCode=isnull(a.CityPostalCode,''),a.Vacations
				From [sal].[vLogAgents] a
		Else
			Select a.CustomerID,a.LogAgentID,
				LogAgentName=isnull(b.LogAgentName,''),
				b.Gln,b.ATypeID,b.ATypeName,b.GlnActive,
				a.Active,a.OrdNum,
				Address=isnull(b.Address,''),
				CityID=isnull(b.CityID,0),
				PostalCode=isnull(b.PostalCode,''),
				CityName=isnull(b.CityName,''),
				ProvCode=isnull(b.ProvCode,''),
				ProvinceName=isnull(b.ProvinceName,''),
				CityPostalCode=isnull(b.CityPostalCode,''),b.Vacations
				From [sal].[LogAgentCust] a
				Left Outer Join [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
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

Create Or Alter Procedure [sal].[uspGetCrudLogAgentCust] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.LogAgentID,LogAgentName=isnull(b.LogAgentName,''),
			City=case when b.cityname is null then '' 
				else b.ProvCode+' '+rtrim(b.CityName) end,
			Gln=isnull(b.Gln,''),a.Active,a.OrdNum
			From [sal].[LogAgentCust] a
			Left Outer Join [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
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

Create Or Alter Procedure [sal].[uspUpdCrudLogAgentCust]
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
			Delete From [sal].[LogAgentCust]
				Where CustomerID=@EntityID and LogAgentID Not in
					(Select LogAgentID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LogAgentID int)) 
			Update [sal].[LogAgentCust]
				Set Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[LogAgentCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LogAgentID int,Active bit,OrdNum tinyint) x
				Where a.CustomerID=@EntityID and a.LogAgentID=x.LogAgentID
			Insert Into [sal].[LogAgentCust]
				(CustomerID,LogAgentID,Active,OrdNum,UpdUser)
				Select @EntityID,x.LogAgentID,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,LogAgentID int,Active bit,
						OrdNum tinyint) x
					Left Outer Join [sal].[LogAgentCust] y On 
						@EntityID=y.CustomerID and x.LogAgentID=y.LogAgentID
					Where y.CustomerID Is Null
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
	OBJECT_ID(N'[sal].[uspGetDocsLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsLogAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsLogAgents]
GO

Create Or Alter Procedure [sal].[uspGetDocsLogAgents] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(700),@Sql varchar(1000)
		Set @Source='[sal].[vLogAgents]'
		Set @Columns='LogAgentID,LogAgentName,active,enabled,cuit,ivaid,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provcode,provincename,
			vacations,notedel,atypeid,atypename,gln,glnactive' 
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

Create Or Alter Procedure [sal].[uspUpdDocsLogAgents]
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
			Update [sal].[Customers]
				Set Name=x.Name,Active=x.Active,
					Cuit=x.Cuit,IvaID=x.IvaID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LogAgentID int,Name varchar(50),
						Active bit,Cuit char(11),IvaID tinyint,
						AddressStreet varchar(80),
						AddressNumber varchar(10),
						AddressFloor tinyint,
						AddressNote varchar(200),CityID int,
						PostalCode char(8),
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.CustomerID=x.LogAgentID	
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
