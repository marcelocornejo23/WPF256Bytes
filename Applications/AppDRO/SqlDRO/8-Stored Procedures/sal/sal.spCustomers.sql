IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCustomers]
GO

Create Procedure [sal].[uspGetCustomers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec sal.uspGetCustomers '',0,'marcelo'
--Exec sal.uspGetCustomers 'L',0,'marcelo'
--Exec sal.uspGetCustomers '111',0,'marcelo'
--Exec sal.uspGetCustomers '30999003156',0,'marcel
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.CustomerID,a.Name,b.provcode,
				cityname=b.name,a.active,a.phone,a.cuit
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Else
			Begin
				If Len(@SearchText)<6
					Select a.CustomerID,a.Name,b.provcode,
						cityname=b.name,a.active,a.phone,a.cuit
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.CustomerID
							and a.Enabled=1
							and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
				Else
					Select a.CustomerID,a.Name,b.provcode,
						cityname=b.name,a.active,a.phone,a.cuit
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (Len(@SearchText)=11 and a.Cuit=@SearchText)
							and a.Enabled=1
							and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [sal].[uspGetCrudCustomers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(4000)
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Source='[sal].[vCustomers]'
		Set @Columns='CustomerID,name,active,enabled,admdoc,CustTypeID,
			paytypeid,paymethid,daysval,daysexp,discexp,daysfin,discfin,
			spersonid,persale,perpaid,
			taxname,cuit,ivaid,gciatypeid,gciainsc,ingbtypeid,ingbinsc,
			accdeuid,accacrid,addressstreet,addressnumber,addressfloor,addressnote,
			postalcode,cityid,cityname,citypostalcode,provcode,provincename,email,
			phone,fax,contact,schedule,note,upduser,upddate,creuser,credate,
			accdeuname,accacrname,discount1,discount2,discountg,fdiscount,ownchecks,
			vacations,vacationsdateini,vacationsdateend,noteinv,custpayid,custpayname,
			limcredctr,limcredinv,limcredval,limcredday,ivaname,paytypename,paymethname,
			invprod,invtypeid,smanagerid,amanagerid,plistid,
			finprice,doctypeid,remcopies,invcopies,notedoc,notedel,atypeid,gln,
			glnactive,discount3,discount4,panelgroupid' 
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


Create Procedure [sal].[uspRepCustomers]
(
	@Filter int,
	@InvTypeID tinyint,@GroupID tinyint,
	@SPersonID int,@SManagerID int,
	@AManagerID int,@PListID int,
	@CustTypeID tinyint,@ATypeID tinyint,
	@PayTypeID tinyint,
	@ProvinceID int,@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
			a.Discount1,a.Discount2,a.DiscountG,a.FDiscount,a.OwnChecks,
			a.SPersonID,SPersonName=isnull(w.Name,'SIN ASIGNAR'),a.PerSale,a.PerPaid,
			a.VacationsDateIni,a.VacationsDateEnd,
			a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv,
			a.CustTypeID,CustTypeName=isnull(b.Name,'SIN ASIGNAR'),a.PostalCode,
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.PayMethID,a.DaysVal,
			a.DaysExp,a.DiscExp,a.DaysFin,a.DiscFin,a.SPersonID,a.PerSale,a.PerPaid,
			a.CityID,CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvCode=isnull(d.ProvCode,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR'),
			a.FinPrice,a.PListID,PListName=isnull(v.Name,'SIN ASIGNAR'),
			a.SManagerID,SManagerName=isnull(x.Name,'SIN ASIGNAR'),
			a.AManagerID,AManagerName=isnull(y.Name,'SIN ASIGNAR'),
			a.Gln,a.GlnActive,a.ATypeID,ATypeName=isnull(z.Name,'SIN ASIGNAR')
			From [sal].[Customers] a
			Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[GciasRegimenes] g On a.GciaTypeID=g.GciaTypeID
			Left Outer Join [sal].[PriceList] v On a.PListID=v.PListID
			Left Outer Join [sal].[vSalesPersons] w On a.SPersonID=w.SPersonID
			Left Outer Join [sal].[vSalesManagers] x On a.SManagerID=x.SManagerID
			Left Outer Join [sal].[vAccountsManagers] y On a.AManagerID=y.AManagerID
			Left Outer Join [snt].[AgentTypes] z On a.ATypeID=z.ATypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.CustomerID In 
					(Select CustomerID From [sal].[vInvTypeCust] Where InvTypeID=@InvTypeID))
				and (@SPersonID=0 or @SPersonID=a.SPersonID or (@SPersonID=100 and f.Name Is Null))
				and (@SManagerID=0 or @SManagerID=a.SManagerID or (@SManagerID=100 and f.Name Is Null))
				and (@AManagerID=0 or @AManagerID=a.AManagerID or (@AManagerID=100 and f.Name Is Null))
				and (@CustTypeID=0 or @CustTypeID=a.CustTypeID or (@CustTypeID=100 and b.Name Is Null))
				and (@ATypeID=0 or @ATypeID=a.ATypeID or (@ATypeID=100 and z.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID=0 or @ProvinceID=d.ProvinceID or (@ProvinceID=100 and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=1000 and g.Name Is Null))
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.Enabled=1
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomers]

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsCustomers]
GO


Create Procedure [sal].[uspAddCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSubAccounts varchar(100),@XmlPathAdmDocs varchar(100),
	@XmlPathFacTypes varchar(100),@XmlPathPercepcionesIB varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathEmails varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathBusinessAgents varchar(100),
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
			Insert Into [sal].[Customers]
				(Name,Active,AdmDoc,CustTypeID,PayTypeID,PayMethID,
					DaysVal,DaysExp,DiscExp,DaysFin,DiscFin,
					SPersonID,PerSale,PerPaid,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscountG,FDiscount,OwnChecks,
					VacationsDateIni,VacationsDateEnd,NoteInv,CustPayID,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,CreUser,
					InvProd,InvTypeID,PListID,
					FinPrice,DocTypeID,RemCopies,InvCopies,NoteDoc,NoteDel,
					ATypeID,Gln,GlnActive,Discount3,Discount4,PanelGroupID)
				Select Name,Active,AdmDoc,CustTypeID,PayTypeID,PayMethID,
					DaysVal,DaysExp,DiscExp,DaysFin,DiscFin,
					SPersonID,PerSale,PerPaid,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscountG,FDiscount,OwnChecks,
					VacationsDateIni,VacationsDateEnd,NoteInv,CustPayID,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,@UserLog,
					InvProd,InvTypeID,PListID,
					FinPrice,DocTypeID,RemCopies,InvCopies,NoteDoc,NoteDel,
					ATypeID,Gln,GlnActive,Discount3,Discount4,PanelGroupID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						PayMethID tinyint,DaysVal int,
						DaysExp int,DiscExp smallmoney,
						DaysFin int,DiscFin smallmoney,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID int,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),OwnChecks bit,
						AddressStreet varchar(80),NoteInv varchar(250),
						AddressNumber varchar(10),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),CustPayID int,
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscountG decimal,
						FDiscount bit,VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						InvProd bit,InvTypeID int,PListID int,FinPrice bit,DocTypeID int,
						RemCopies int,InvCopies int,NoteDoc varchar(250),
						NoteDel varchar(250),ATypeID int,Gln char(13),GlnActive bit,
						Discount3 smallmoney,Discount4 smallmoney,PanelGroupID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudSubAccounts] @XmlPathSubAccounts,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [gen].[uspUpdCrudEmailsCust] @XmlPathEmails,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudLogAgentCust] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudBusinessAgentCust] @XmlPathBusinessAgents,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspUpdCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSubAccounts varchar(100),@XmlPathAdmDocs varchar(100),
	@XmlPathFacTypes varchar(100),@XmlPathPercepcionesIB varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathEmails varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathBusinessAgents varchar(100),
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
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					CustTypeID=x.CustTypeID,PayTypeID=x.PayTypeID,
					PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DaysExp=x.DaysExp,DiscExp=x.DiscExp,
					DaysFin=x.DaysFin,DiscFin=x.DiscFin,
					SPersonID=x.SPersonID,PerSale=x.PerSale,PerPaid=x.PerPaid,
					TaxName=x.TaxName,Cuit=x.Cuit,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,CustPayID=x.CustPayID,
					AddressFloor=x.AddressFloor,NoteInv=x.NoteInv,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,OwnChecks=x.OwnChecks,
					Discount1=x.Discount1,Discount2=x.Discount2,
					DiscountG=x.DiscountG,FDiscount=x.FDiscount,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					UpdUser=@UserLog,UpdDate=GETDATE(),
					InvProd=x.InvProd,InvTypeID=x.InvTypeID,
					PListID=x.PListID,FinPrice=x.FinPrice,DocTypeID=x.DocTypeID,
					RemCopies=x.RemCopies,InvCopies=x.InvCopies,
					NoteDoc=x.NoteDoc,NoteDel=x.NoteDel,ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,PanelGroupID=x.PanelGroupID,
					Discount3=x.Discount3,Discount4=x.Discount4
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						PayMethID tinyint,DaysVal int,
						DaysExp int,DiscExp smallmoney,
						DaysFin int,DiscFin smallmoney,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID int,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),OwnChecks bit,
						AddressStreet varchar(80),
						AddressNumber varchar(10),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,CustPayID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),NoteInv varchar(250),
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscountG decimal,
						FDiscount bit,VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						InvProd bit,InvTypeID int,PListID int,FinPrice bit,DocTypeID int,
						RemCopies int,InvCopies int,NoteDoc varchar(250),
						NoteDel varchar(250),ATypeID int,Gln char(13),GlnActive bit,
						Discount3 smallmoney,Discount4 smallmoney,PanelGroupID int) x
				Where a.CustomerID=x.CustomerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select CustomerID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustomerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudSubAccounts] @XmlPathSubAccounts,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [gen].[uspUpdCrudEmailsCust] @XmlPathEmails,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudLogAgentCust] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudBusinessAgentCust] @XmlPathBusinessAgents,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspUpdDocsCustomers]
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
					CustTypeID=x.CustTypeID,PayTypeID=x.PayTypeID,
					PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DaysExp=x.DaysExp,DiscExp=x.DiscExp,
					DaysFin=x.DaysFin,DiscFin=x.DiscFin,
					Cuit=x.Cuit,OwnChecks=x.OwnChecks,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=isnull(x.AccDeuID,''),
					AccAcrID=isnull(x.AccAcrID,''),
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,Phone=x.Phone,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Discount1=x.Discount1,Discount2=x.Discount2,
					DiscountG=x.DiscountG,FDiscount=x.FDiscount,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					CustPayID=x.CustPayID,UpdUser=@UserLog,UpdDate=GETDATE(),
					InvProd=x.InvProd,InvTypeID=x.InvTypeID,
					SPersonID=x.SPersonID,PerSale=x.PerSale,PerPaid=x.PerPaid,
					PListID=x.PListID,FinPrice=x.FinPrice,DocTypeID=x.DocTypeID,
					RemCopies=x.RemCopies,InvCopies=x.InvCopies,
					NoteDoc=x.NoteDoc,NoteDel=x.NoteDel,ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,PanelGroupID=x.PanelGroupID,
					Discount3=x.Discount3,Discount4=x.Discount4
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,
						CustTypeID tinyint,PayTypeID tinyint,
						PayMethID tinyint,DaysVal int,
						DaysExp int,DiscExp smallmoney,
						DaysFin int,DiscFin smallmoney,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						Cuit char(11),IvaID tinyint,CustPayID int,
						GciaTypeID int,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),OwnChecks bit,
						AddressStreet varchar(80),
						AddressNumber varchar(10),
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Phone varchar(200),
						Discount1 decimal,Discount2 decimal,DiscountG decimal,
						FDiscount bit,VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						InvProd bit,InvTypeID int,PListID int,FinPrice bit,DocTypeID int,
						RemCopies int,InvCopies int,NoteDoc varchar(250),
						NoteDel varchar(250),ATypeID int,Gln char(13),GlnActive bit,
						Discount3 smallmoney,Discount4 smallmoney,PanelGroupID int) x
				Where a.CustomerID=x.CustomerID	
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

Create Procedure [sal].[uspDelCrudCustomers] 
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
		Delete From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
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

Create Procedure [sal].[uspActCrudCustomers] 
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
		Update [sal].[Customers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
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



