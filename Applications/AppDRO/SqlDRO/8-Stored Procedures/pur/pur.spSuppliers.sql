IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepSuppliersGen]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepSuppliersGen]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspRepSuppliersCom]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspRepSuppliersCom]
GO


--Exec [pur].[uspRepSuppliersCom] 0,0,0,100,'','',0,0,0,'mc'


Create Procedure [pur].[uspRepSuppliersCom]
(
	@Filter int,
	@InvTypeID tinyint,@GroupID tinyint,
	@SuppTypeID int,
	@FilComID char(10),@FilPayID char(6),
	@PayTypeID int,@PayMethID int,
	@DaysExp char(3),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,a.Name,a.Active,
			a.CityID,a.CityName,a.ProvCode,a.ProvinceID,a.ProvinceName,
			a.InvTypeID,a.SuppTypeID,
			a.PayTypeID,a.PayMethID,a.DaysExp,a.FDiscount,
			InvTypeName=isnull(b.Name,''),
			SuppTypeName=isnull(d.Name,''),FilComName=isnull(e.Name,''),
			FilPayName=isnull(f.Name,''),PayTypeName=isnull(g.Name,''),
			PayMethName=isnull(h.Name,''),DaysExpName=isnull(i.Name,''),
			FDiscountName=isnull(j.Name,'')
			From [pur].[vSuppliers] a
			Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
			Left Outer Join [pur].[SupplierTypes] d On a.SuppTypeID=d.SuppTypeID
			Left Outer Join [pur].[vFacComPayTypeMethDays] e On e.IdStr=
				Right('00'+Convert(varchar(2),a.PayTypeID),2)+
				Right('00'+Convert(varchar(2),a.PayMethID),2)+
				Right('000'+Convert(varchar(3),a.DaysExp),3)
			Left Outer Join [pur].[vFacComPayTypeDays] f On f.IdStr=
				Right('00'+Convert(varchar(2),a.PayTypeID),2)+
				Right('000'+Convert(varchar(3),a.DaysExp),3)
			Left Outer Join [pur].[vFacComPayTypes] g On a.PayTypeID=g.PayTypeID
			Left Outer Join [pur].[vFacComPayMeths] h On a.PayMethID=h.PayMethID
			Left Outer Join [pur].[vFacComDaysExp] i On a.DaysExp=i.DaysExp
			Left Outer Join [pur].[vFacComFDiscount] j On Convert(int,a.FDiscount)=j.FDiscount
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.SupplierID In 
					(Select SupplierID From [pur].[vInvTypesEnt] Where InvTypeID=@InvTypeID)
					 or (@InvTypeID=100 and b.Name Is Null))
				and (@SuppTypeID=0 or @SuppTypeID=a.SuppTypeID or (@SuppTypeID=100 and d.Name Is Null))
				and (@FilComID='' or @FilComID=
					Right('00'+Convert(varchar(2),a.PayTypeID),2)+
					Right('00'+Convert(varchar(2),a.PayMethID),2)+
					Right('000'+Convert(varchar(3),a.DaysExp),3))
				and (@FilPayID='' or @FilPayID=
					Right('00'+Convert(varchar(2),a.PayTypeID),2)+
					Right('000'+Convert(varchar(3),a.DaysExp),3))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID)
				and (@PayMethID=0 or @PayMethID=a.PayMethID)
				and (@DaysExp='' or Convert(int,@DaysExp)=a.DaysExp)
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.Enabled=1
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspRepSuppliersGen]
(
	@Filter int,
	@InvTypeID tinyint,@GroupID tinyint,
	@SuppTypeID tinyint,
	@ProvinceID tinyint,@CityID int,
	@ATypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.SupplierID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.VacationsDateIni,a.VacationsDateEnd,a.NoteInv,
			a.SuppTypeID,SuppTypeName=isnull(b.Name,''),a.PostalCode,
			a.CityID,a.CityName,a.CityPostalCode,
			a.ProvCode,a.ProvinceName,
			a.IvaID,IvaName=isnull(e.Name,''),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,''),
			a.GciaInsc,a.GciaInscID,GciaInscName=isnull(h.Name,''),
			a.GciaComm,a.GciaIvaE,a.GciaIvaM,
			a.GciaExcIni,a.GciaExcEnd,a.GciaExcPer,
			a.IngBExcIni,a.IngBExcEnd,a.IngBExcPer,			
			a.InvProd,a.InvTypeID,a.ATypeID,ATypeName=isnull(z.Name,''),a.Gln,a.GlnActive,
			a.PayTypeID,a.PayTypeName,a.PayMethID,a.PayMethName,a.DaysVal,
			a.DaysExp,a.DiscExp,a.DaysFin,a.DiscFin,
			a.Discount1,a.Discount2,a.DiscountG,a.FDiscount,
			a.GciaTypeID,a.GciaTypeName,a.AccDeuID,a.AccDeuName,a.AccAcrID,a.AccAcrName,
			a.Discount3,a.Discount4
			From [pur].[vSuppliers] a
			Left Outer Join [pur].[SupplierTypes] b On a.SuppTypeID=b.SuppTypeID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[GciasInscTypes] h On a.GciaInscID=h.GciaInscID
			Left Outer Join [pur].[InvTypes] y On a.InvTypeID=y.InvTypeID
			Left Outer Join [snt].[AgentTypes] z On a.ATypeID=z.ATypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.SupplierID In 
					(Select SupplierID From [pur].[vInvTypesEnt] Where InvTypeID=@InvTypeID)
					 or (@InvTypeID=100 and y.Name Is Null))
				and (@SuppTypeID=0 or @SuppTypeID=a.SuppTypeID or (@SuppTypeID=100 and b.Name Is Null))
				and (@ATypeID=0 or @ATypeID=a.ATypeID or (@ATypeID=100 and z.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and a.CityName=''))
				and (@ProvinceID=0 or @ProvinceID=a.ProvinceID or (@ProvinceID=100 and a.ProvinceName=''))
				and (@GroupID=0 or a.SupplierID In (Select SupplierID From [pur].[ufnGetSupplierGroups](@GroupID)))
				and a.Enabled=1
				and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudSuppliers]
GO

Create Procedure [pur].[uspGetSuppliers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec pur.uspGetSuppliers '',0,'marcelo'
--Exec pur.uspGetSuppliers 'L',0,'marcelo'
--Exec pur.uspGetSuppliers '43',0,'marcelo'
--Exec pur.uspGetSuppliers '30583783519',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.SupplierID,a.Name,b.provcode,
				cityname=b.name,a.active,a.phone,a.cuit
				From [pur].[Suppliers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
		Else
			Begin
				If Len(@SearchText)<6
					Select a.SupplierID,a.Name,b.provcode,
						cityname=b.name,a.active,a.phone,a.cuit
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.SupplierID
							and a.Enabled=1
							and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
				Else
					Select a.SupplierID,a.Name,b.provcode,
						cityname=b.name,a.active,a.phone,a.cuit
						From [pur].[Suppliers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
							and a.SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions](@UserLog))
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [pur].[uspGetCrudSuppliers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(3000)
		Declare @Filter varchar(200)=' and SupplierID Not In (Select SupplierID From [pur].[ufnGetUserSuppRestrictions]('''+@UserLog+'''))'
		Set @Source='[pur].[vSuppliers]'
		Set @Columns='SupplierID,name,active,enabled,admdoc,supptypeid,taxname,cuit,ivaid,
			gciainsc,gciainscid,gciacomm,gciaivae,
			gciaexcini,gciaexcend,gciaexcper,gciaivam,
			ingbtypeid,ingbinsc,ingbexcini,ingbexcend,ingbexcper,
			accdeuid,accacrid,cai,caiexp,bankid,bankaccount,cbu,email,phone,fax,contact,
			addressstreet,addressnumber,addressfloor,addressnote,postalcode,
			cityid,cityname,citypostalcode,provcode,provincename,
			schedule,note,upduser,upddate,creuser,credate,noteinv,supppayid,supppayname,
			vacations,VacationsDateIni,VacationsDateEnd,
			invprod,invtypeid,atypeid,gln,glnactive,panelgroupid,
			paytypeid,paytypename,paymethid,paymethname,daysexp,
			gciatypeid,accdeuid,accdeuname,accacrid,accacrname'			
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition+@Filter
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsSuppliers]
GO

Create Procedure [pur].[uspAddCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSubAccounts varchar(100),@XmlPathAdmDocs varchar(100),
	@XmlPathFacTypes varchar(100),@XmlPathRetencionesIB varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathEmails varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathLaboratories varchar(100),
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
			Insert Into [pur].[Suppliers]
				(Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					GciaInsc,GciaInscID,GciaComm,
					GciaIvaE,GciaIvaM,
					GciaExcIni,GciaExcEnd,GciaExcPer,
					IngBTypeID,IngBInsc,
					IngBExcIni,IngBExcEnd,IngBExcPer,PanelGroupID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,NoteInv,SuppPayID,
					ATypeID,Gln,GlnActive,InvTypeID,InvProd,
					VacationsDateIni,VacationsDateEnd,CreUser)
				Select Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
					GciaInsc,GciaInscID,GciaComm,
					GciaIvaE,GciaIvaM,
					GciaExcIni,GciaExcEnd,GciaExcPer,
					IngBTypeID,IngBInsc,
					IngBExcIni,IngBExcEnd,IngBExcPer,PanelGroupID,
					Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,NoteInv,SuppPayID,
					ATypeID,Gln,GlnActive,InvTypeID,InvProd,
					VacationsDateIni,VacationsDateEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaInsc char(10),GciaInscID tinyint,GciaComm smallmoney,
						GciaIvaE smallmoney,GciaIvaM smallmoney,
						GciaExcIni date,GciaExcEnd date,GciaExcPer smallmoney,
						IngBTypeID tinyint,IngBInsc char(10),
						IngBExcIni date,IngBExcEnd date,IngBExcPer smallmoney,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),SuppPayID int,
						AddressStreet varchar(80),PanelGroupID int,
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						VacationsDateIni date,VacationsDateEnd date,
						InvTypeID tinyint,InvProd bit,
						ATypeID int,Gln char(13),GlnActive bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSubAccounts] @XmlPathSubAccounts,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypesEnt] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [gen].[uspUpdCrudEmailsSupp] @XmlPathEmails,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLogAgentSupp] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLaboratoriesSupp] @XmlPathLaboratories,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspUpdCrudSuppliers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSubAccounts varchar(100),@XmlPathAdmDocs varchar(100),
	@XmlPathFacTypes varchar(100),@XmlPathRetencionesIB varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathEmails varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathLaboratories varchar(100),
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
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					SuppTypeID=x.SuppTypeID,TaxName=x.TaxName,
					Cuit=x.Cuit,IvaID=x.IvaID,
					GciaInsc=x.GciaInsc,GciaInscID=x.GciaInscID,
					GciaComm=x.GciaComm,
					GciaIvaE=x.GciaIvaE,GciaIvaM=x.GciaIvaM,
					GciaExcIni=x.GciaExcIni,GciaExcEnd=x.GciaExcEnd,
					GciaExcPer=x.GciaExcPer,
					IngBTypeID=x.IngBTypeID,IngBInsc=x.IngBInsc,
					IngBExcIni=x.IngBExcIni,IngBExcEnd=x.IngBExcEnd,
					IngBExcPer=x.IngBExcPer,
					Cai=x.Cai,CaiExp=x.CaiExp,BankID=x.BankID,
					BankAccount=x.BankAccount,CBU=x.CBU,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,SuppPayID=x.SuppPayID,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					InvTypeID=x.InvTypeID,InvProd=x.InvProd,
					ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,
					PanelGroupID=x.PanelGroupID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,Name varchar(50),Active bit,AdmDoc bit,
						GroupID tinyint,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaInsc char(10),GciaInscID tinyint,GciaComm smallmoney,
						GciaIvaE smallmoney,GciaIvaM smallmoney,
						GciaExcIni date,GciaExcEnd date,GciaExcPer smallmoney,
						IngBTypeID tinyint,IngBInsc char(10),
						IngBExcIni date,IngBExcEnd date,IngBExcPer smallmoney,
						AccDeuID char(7),AccAcrID char(7),
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),
						AddressStreet varchar(80),PanelGroupID int,
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,SuppPayID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						Contact varchar(200),Schedule varchar(200),
						VacationsDateIni date,VacationsDateEnd date,
						InvTypeID tinyint,InvProd bit,
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.SupplierID=x.SupplierID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select SupplierID 
				From OpenXml (@iDoc,@XmlPath,2) With (SupplierID int))			
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudSubAccounts] @XmlPathSubAccounts,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudAdmDocSupp] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudFacTypesEnt] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudRetencionesIBSupp] @XmlPathRetencionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesSupp] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [gen].[uspUpdCrudEmailsSupp] @XmlPathEmails,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLogAgentSupp] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [pur].[uspUpdCrudLaboratoriesSupp] @XmlPathLaboratories,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pur].[uspUpdDocsSuppliers]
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
					SuppTypeID=x.SuppTypeID,SuppPayID=x.SuppPayID,
					Cuit=x.Cuit,IvaID=x.IvaID,
					GciaInsc=x.GciaInsc,GciaInscID=x.GciaInscID,
					GciaComm=x.GciaComm,GciaIvaE=x.GciaIvaE,
					GciaExcIni=x.GciaExcIni,GciaExcEnd=x.GciaExcEnd,
					GciaExcPer=x.GciaExcPer,GciaIvaM=x.GciaIvaM,
					IngBTypeID=x.IngBTypeID,IngBInsc=x.IngBInsc,
					IngBExcIni=x.IngBExcIni,IngBExcEnd=x.IngBExcEnd,
					IngBExcPer=x.IngBExcPer,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,Phone=x.Phone,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					UpdUser=@UserLog,UpdDate=GETDATE(),
					InvProd=x.InvProd,InvTypeID=x.InvTypeID,
					ATypeID=x.ATypeID,Gln=x.Gln,GlnActive=x.GlnActive
				From [pur].[Suppliers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (SupplierID int,Name varchar(50),Active bit,
						GroupID tinyint,SuppTypeID tinyint,
						TaxName varchar(50),Cuit char(11),SuppPayID int,
						IvaID tinyint,
						GciaInsc char(10),GciaInscID tinyint,GciaComm smallmoney,
						GciaIvaE smallmoney,GciaIvaM smallmoney,
						GciaExcIni date,GciaExcEnd date,GciaExcPer smallmoney,
						IngBTypeID tinyint,IngBInsc char(10),
						IngBExcIni date,IngBExcEnd date,IngBExcPer smallmoney,
						Cai char(14),CaiExp smalldatetime,BankID int,
						BankAccount char(16),CBU char(22),
						AddressStreet varchar(80),
						AddressNumber varchar(10),NoteInv varchar(250),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Phone varchar(200),
						VacationsDateIni date,VacationsDateEnd date,
						InvProd bit,InvTypeID int,
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.SupplierID=x.SupplierID	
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudSuppliers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudSuppliers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudSuppliers]
GO

Create Procedure [pur].[uspDelCrudSuppliers] 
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
		Delete From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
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

Create Procedure [pur].[uspActCrudSuppliers] 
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
		Update [pur].[Suppliers]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Suppliers]
			Where SupplierID In (Select SupplierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SupplierID int))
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




