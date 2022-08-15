Create Or Alter Procedure [pur].[uspGetAgents]
(
	@SearchText varchar(100),@SearchByID bit,
	@UserLog varchar(20)
)
As
--Exec pur.uspGetAgents '',0,'marcelo'
--Exec pur.uspGetAgents 'L',0,'marcelo'
--Exec pur.uspGetAgents '443',0,'marcelo'
--Exec pur.uspGetAgents '30589508072',0,'marcelo'
--Exec pur.uspGetAgents '7795355000005',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select AgentID,AgentName,CityID,CityName,ProvCode,
				Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
				Address,AddressNote,
				PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
				From [pur].[vAgents]
				Where @SearchText='' 
					OR Substring(AgentName,1,len(@SearchText))=@SearchText
		Else
			Begin
				If Len(@SearchText)<6
					Select AgentID,AgentName,CityID,CityName,ProvCode,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [pur].[vAgents]
						Where Convert(int,@SearchText)=AgentID
				Else
					Select AgentID,AgentName,CityID,CityName,ProvCode,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [pur].[vAgents]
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

Create or Alter Procedure [pur].[uspGetAgentsSupp] 
(
	@EntityID int,@AgentID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select SupplierID=0,a.AgentID,a.AgentName,a.Cuit,a.Gln,
			a.ATypeID,a.ATypeName,a.GlnActive,
			a.Active,OrdNum=0,a.Address,a.AddressNote,
			CityID=isnull(a.CityID,0),
			PostalCode=isnull(a.PostalCode,''),
			CityName=isnull(a.CityName,''),
			ProvCode=isnull(a.ProvCode,''),
			ProvinceName=isnull(a.ProvinceName,''),
			CityPostalCode=isnull(a.CityPostalCode,''),
			a.Vacations,a.ExcepCompras
			From [pur].[vAgents] a
			Where a.AgentID=@AgentID
		Union
		Select a.SupplierID,a.AgentID,
			AgentName=isnull(b.AgentName,''),b.Cuit,
			b.Gln,b.ATypeID,b.ATypeName,b.GlnActive,
			case when a.Active=0 then 0 else b.Active end,
			a.OrdNum,Address=isnull(b.Address,''),
			AddressNote=isnull(b.AddressNote,''),
			CityID=isnull(b.CityID,0),
			PostalCode=isnull(b.PostalCode,''),
			CityName=isnull(b.CityName,''),
			ProvCode=isnull(b.ProvCode,''),
			ProvinceName=isnull(b.ProvinceName,''),
			CityPostalCode=isnull(b.CityPostalCode,''),
			b.Vacations,b.ExcepCompras
			From [pur].[AgentsSupp] a
			Left Outer Join [pur].[vAgents] b On a.AgentID=b.AgentID
			Where a.SupplierID=@EntityID
				and a.AgentID<>@AgentID
				and b.AgentID is not null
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

Create or Alter  Procedure [pur].[uspGetCrudAgentsSupp] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.AgentID,AgentName=isnull(b.AgentName,''),
			City=case when b.cityname is null then '' 
				else b.ProvCode+' '+rtrim(b.CityName) end,
			Gln=isnull(b.Gln,''),a.Active,a.OrdNum
			From [pur].[AgentsSupp] a
			Left Outer Join [snt].[vAgents] b On a.AgentID=b.AgentID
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

Create Or Alter Procedure [pur].[uspUpdCrudAgentsSupp]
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
			Delete From [pur].[AgentsSupp]
				Where SupplierID=@EntityID and AgentID Not in
					(Select AgentID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AgentID int)) 
			Update [pur].[AgentsSupp]
				Set Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[AgentsSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AgentID int,Active bit,OrdNum tinyint) x
				Where a.SupplierID=@EntityID and a.AgentID=x.AgentID
			Insert Into [pur].[AgentsSupp]
				(SupplierID,AgentID,Active,OrdNum,UpdUser)
				Select @EntityID,x.AgentID,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,AgentID int,Active bit,
						OrdNum tinyint) x
					Left Outer Join [pur].[AgentsSupp] y On 
						@EntityID=y.SupplierID and x.AgentID=y.AgentID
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

Create Or Alter Procedure [pur].[uspGetDocsAgents] 
(
		@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(700),@Sql varchar(1000)
		Set @Source='[pur].[vAgents]'
		Set @Columns='AgentID,AgentName,active,enabled,cuit,ivaid,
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


