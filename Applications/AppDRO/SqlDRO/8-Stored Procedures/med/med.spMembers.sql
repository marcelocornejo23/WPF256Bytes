Create Or Alter Procedure [med].[uspGetMembers]
(
	@SearchText varchar(100),@SearchByID bit,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.MemberID,a.Name,a.Active,
				a.MembCode,a.Cuil,a.Dni,a.email,a.Phone,a.WhatsApp,a.Contact,
				a.MedInsID,a.MedInsName,a.AgentID,a.DiagnoseID,a.PhysicianID,
				a.AddressStreet,a.AddressNumber,a.AddressFloor,
				a.Address,a.AddressNote,a.ProvCode,a.CityName,
				PostalCode=case when a.PostalCode='' then a.CityPostalCode
					else a.PostalCode end
				From [med].[vMembers] a
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
		Else
			Select a.MemberID,a.Name,a.Active,
				a.MembCode,a.Cuil,a.Dni,a.email,a.Phone,a.WhatsApp,a.Contact,
				a.MedInsID,a.MedInsName,a.AgentID,a.DiagnoseID,a.PhysicianID,
				a.AddressStreet,a.AddressNumber,a.AddressFloor,
				a.Address,a.AddressNote,a.ProvCode,a.CityName,
				PostalCode=case when a.PostalCode='' then a.CityPostalCode
					else a.PostalCode end
				From [med].[vMembers] a
				Where Convert(int,@SearchText)=a.MemberID
					and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Or Alter Procedure [med].[uspGetCrudMembers] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(3000)
		Set @Source='[med].[vMembers]'
		Set @Columns='MemberID,name,active,enabled,membcode,Dni,
			Cuil,email,phone,whatsapp,contact,medinsid,medinsname,
			agentid,diagnoseid,physicianid,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provcode,provincename
			note,upduser,upddate,creuser,credate'			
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

Create Or Alter Procedure [med].[uspAddCrudMembers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Insert Into [med].[Members]
				(Name,Active,MembCode,Dni,Cuil,
					MedInsID,AgentID,DiagnoseID,PhysicianID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Contact,WhatsApp,
					Note,CreUser)
				Select Name,Active,MembCode,Dni,Cuil,
					MedInsID,AgentID,DiagnoseID,PhysicianID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Contact,WhatsApp,
					Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,MembCode varchar(20),
						Cuil char(13),Dni char(8),MedInsID int,
						AgentID int,DiagnoseID int,PhysicianID int,
						AddressStreet varchar(80),AddressNumber varchar(10),
						AddressFloor tinyint,
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Contact varchar(200),
						WhatsApp varchar(200),Note varchar(250))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [med].[uspUpdCrudMembers]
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
			Update [med].[Members]
				Set Name=x.Name,Active=x.Active,MembCode=x.MembCode,
					Cuil=x.Cuil,Dni=x.Dni,MedInsID=x.MedInsID,
					AgentID=x.AgentID,DiagnoseID=x.DiagnoseID,
					PhysicianID=x.PhysicianID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Contact=x.Contact,
					Note=x.Note,WhatsApp=x.WhatsApp,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [med].[Members] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (MemberID int,Name varchar(50),Active bit,
						MembCode varchar(20),Cuil char(13),Dni char(8),
						MedInsID int,AgentID int,DiagnoseID int,PhysicianID int,
						AddressStreet varchar(80),AddressNumber varchar(10),
						AddressFloor tinyint,
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Contact varchar(200),
						WhatsApp varchar(200),Note varchar(250)) x
				Where a.MemberID=x.MemberID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select MemberID 
				From OpenXml (@iDoc,@XmlPath,2) With (MemberID int))			
			Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [med].[uspDelCrudMembers] 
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
		Delete From [med].[Members]
			Where MemberID In (Select MemberID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (MemberID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [med].[uspActCrudMembers] 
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
		Update [med].[Members]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [med].[Members]
			Where MemberID In (Select MemberID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (MemberID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
