Create Or Alter Procedure [snt].[uspUpdDocsAgents]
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
			Update [snt].[Agents]
				Set Name=x.Name,Active=x.Active,
					Cuit=x.Cuit,IvaID=x.IvaID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[Agents] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AgentID int,Name varchar(50),
						Active bit,Cuit char(11),IvaID tinyint,
						AddressStreet varchar(80),
						AddressNumber varchar(10),
						AddressFloor tinyint,
						AddressNote varchar(200),CityID int,
						PostalCode char(8),
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.AgentID=x.AgentID	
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

Create or Alter Procedure [snt].[uspRepAgents]
(
	@Filter int,@ATypeID tinyint,
	@ProvinceID tinyint,@CityID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		If @Filter=4 and @DateIni>'20010101'
			Select a.AgentID,a.Name,a.Active,a.AdmDoc,a.TaxName,
				a.Email,a.Phone,a.Fax,a.Contact,a.Note,a.Schedule,
				a.AddressStreet,a.AddressNumber,a.AddressNumber,
				a.AddressFloor,a.AddressNote,
				a.ATypeID,ATypeName,a.Gln,a.GlnActive,
				a.PostalCode,a.CityID,a.CityName,a.CityPostalCode,
				a.ProvCode,a.ProvinceName,a.IvaID,a.IvaName,a.Cuit,
				a.Vacations,a.VacationsDateIni,a.VacationsDateEnd,
				a.ExcepCompras,a.ExcepVentas,a.ExcepDevVtas,
				a.Compras,a.Ventas,
				a.SNTDateAlta,a.SNTDateModi,a.SNTDateBaja
				From [snt].[vAgents] a
				Where a.SNTDateBaja>=@DateIni and a.SNTDateBaja<dateadd(dd,1,@DateEnd)
					and a.Enabled=1
		Else
			Select a.AgentID,a.Name,a.Active,a.AdmDoc,a.TaxName,
				a.Email,a.Phone,a.Fax,a.Contact,a.Note,a.Schedule,
				a.AddressStreet,a.AddressNumber,a.AddressNumber,
				a.AddressFloor,a.AddressNote,
				a.ATypeID,ATypeName,a.Gln,a.GlnActive,
				a.PostalCode,a.CityID,a.CityName,a.CityPostalCode,
				a.ProvCode,a.ProvinceName,a.IvaID,a.IvaName,a.Cuit,
				a.Vacations,a.VacationsDateIni,a.VacationsDateEnd,
				a.ExcepCompras,a.ExcepVentas,a.ExcepDevVtas,
				a.Compras,a.Ventas,
				a.SNTDateAlta,a.SNTDateModi,a.SNTDateBaja
				From [snt].[vAgents] a
				Where case when @Filter=0 and a.Active=1 then 1
					when @Filter=1 and a.Active=0 then 1
					when @Filter=2 and a.ExcepCompras=1 then 1
					when @Filter=3 and a.ExcepVentas=1 then 1
					when @Filter>3 then 1 else 0 end=1
					and (@ATypeID=0 or @ATypeID=a.ATypeID or (@ATypeID=100 and a.ATypeName=''))
					and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and a.CityName=''))
					and (@ProvinceID=0 or @ProvinceID=a.ProvinceID or (@ProvinceID=100 and a.ProvinceName=''))
					and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [snt].[uspGetAgents]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetAgents '',0,'marcelo'
--Exec pur.uspGetAgents 'L',0,'marcelo'
--Exec pur.uspGetAgents '43',0,'marcelo'
--Exec pur.uspGetAgents '30583783519',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.AgentID,a.Name,a.Active,a.Address,a.AddressNote,
				a.ProvCode,a.CityName,a.ATypeName,a.Vacations,a.ExcepDevVtas,
				PostalCode=case when a.PostalCode='' then a.CityPostalCode
					else a.PostalCode end,a.Cuit,a.GLN,a.Phone,a.Schedule
				From [snt].[vAgents] a
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.AgentID,a.Name,a.Active,a.Address,a.AddressNote,
						a.ProvCode,a.CityName,a.ATypeName,a.Vacations,a.ExcepDevVtas,
						PostalCode=case when a.PostalCode='' then a.CityPostalCode
							else a.PostalCode end,a.Cuit,a.GLN,a.Phone,a.Schedule
						From [snt].[vAgents] a
						Where Convert(int,@SearchText)=a.AgentID
							and a.Enabled=1
				Else
					Select a.AgentID,a.Name,a.Active,a.Address,a.AddressNote,
						a.ProvCode,a.CityName,a.ATypeName,a.Vacations,a.ExcepDevVtas,
						PostalCode=case when a.PostalCode='' then a.CityPostalCode
							else a.PostalCode end,a.Cuit,a.GLN,a.Phone,a.Schedule
						From [snt].[vAgents] a
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Or Alter Procedure [snt].[uspGetCrudAgents] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(3000)
		Set @Source='[snt].[vAgents]'
		Set @Columns='AgentID,name,active,enabled,admdoc,atypeid,gln,
			taxname,cuit,ivaid,email,phone,fax,contact,schedule,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provcode,provincename,
			glnactive,vacations,vacationsdateini,vacationsdateend,
			excepcompras,excepventas,excepdevvtas,compras,ventas,
			sntdatealta,sntdatemodi,sntdatebaja,atypename,ivaname,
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

Create Or Alter Procedure [snt].[uspAddCrudAgents]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),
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
			Insert Into [snt].[Agents]
				(Name,Active,AdmDoc,ATypeID,Gln,TaxName,Cuit,IvaID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,VacationsDateIni,VacationsDateEnd,
					ExcepCompras,ExcepVentas,ExcepDevVtas,
					SNTDateAlta,SNTDateBaja,SNTDateModi,CreUser)
				Select Name,Active,AdmDoc,ATypeID,Gln,TaxName,Cuit,IvaID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,VacationsDateIni,VacationsDateEnd,
					ExcepCompras,ExcepVentas,ExcepDevVtas,
					SNTDateAlta,SNTDateBaja,SNTDateModi,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,
						ATypeID tinyint,Gln char(13),
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						AddressStreet varchar(80),AddressNumber varchar(10),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						ExcepCompras bit,ExcepVentas bit,ExcepDevVtas bit,
						VacationsDateIni date,VacationsDateEnd date,
						SNTDateAlta date,SNTDateModi date,SNTDateBaja date)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [snt].[uspUpdCrudAdmDocs] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [snt].[uspUpdCrudAgents]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),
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
			Update [snt].[Agents]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					ATypeID=x.ATypeID,Gln=x.Gln,TaxName=x.TaxName,
					Cuit=x.Cuit,IvaID=x.IvaID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Note=x.Note,Schedule=x.Schedule,
					ExcepCompras=x.ExcepCompras,ExcepVentas=x.ExcepVentas,
					ExcepDevVtas=x.ExcepDevVtas,
					SNTDateAlta=x.SNTDateAlta,SNTDateModi=x.SNTDateModi,
					SNTDateBaja=x.SNTDateBaja,VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[Agents] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AgentID int,Name varchar(50),Active bit,AdmDoc bit,
						ATypeID tinyint,Gln char(13),
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						AddressStreet varchar(80),AddressNumber varchar(10),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						ExcepCompras bit,ExcepVentas bit,ExcepDevVtas bit,
						VacationsDateIni date,VacationsDateEnd date,
						SNTDateAlta date,SNTDateModi date,SNTDateBaja date) x
				Where a.AgentID=x.AgentID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select AgentID 
				From OpenXml (@iDoc,@XmlPath,2) With (AgentID int))			
			Exec sp_xml_removedocument @iDoc
			Exec [snt].[uspUpdCrudAdmDocs] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [snt].[uspDelCrudAgents] 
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
		Delete From [snt].[Agents]
			Where AgentID In (Select AgentID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AgentID int))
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

Create Or Alter Procedure [snt].[uspActCrudAgents] 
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
		Update [snt].[Agents]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [snt].[Agents]
			Where AgentID In (Select AgentID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AgentID int))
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
