Create Or Alter Procedure [sal].[uspRepCustomersCom]
(
	@Filter int,
	@InvTypeID tinyint,@GroupID tinyint,
	@SPersonID int,@CustTypeID int,
	@FilComID char(10),@FilPayID char(6),
	@PayTypeID int,@PayMethID int,
	@DaysDue char(3),@FDiscount char(1),
	@PListID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,a.Name,a.Active,a.DaysBud,
			a.CityID,a.CityName,a.ProvCode,a.ProvinceID,a.ProvinceName,
			a.InvTypeID,a.SPersonID,a.CustTypeID,a.UtiLic,
			a.PayTypeID,a.PayMethID,a.DaysDue,a.FDiscount,a.PListID,
			a.LimCredInv,a.LimCredDay,LimCredVal=isnull(sum(z.Amount),0),
			InvTypeName=isnull(b.Name,''),SPersonName=isnull(c.Name,''),
			CustTypeName=isnull(d.Name,''),FilComName=isnull(e.Name,''),
			FilPayName=isnull(f.Name,''),PayTypeName=isnull(g.Name,''),
			PayMethName=isnull(h.Name,''),DaysDueName=isnull(i.Name,''),
			FDiscountName=isnull(j.Name,''),PListName=isnull(k.Name,'')
			From [sal].[vCustomers] a
			Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
			Left Outer Join [sal].[SalesPersons] c On a.SPersonID=c.SPersonID
			Left Outer Join [sal].[CustomerTypes] d On a.CustTypeID=d.CustTypeID
			Left Outer Join [sal].[vFacComPayTypeMethDays] e On e.IdStr=
				Right('00'+Convert(varchar(2),a.PayTypeID),2)+
				Right('00'+Convert(varchar(2),a.PayMethID),2)+
				Right('000'+Convert(varchar(3),a.DaysDue),3)+
				Convert(char(1),a.FDiscount)+
				Right('00'+Convert(varchar(2),a.PListID),2)
			Left Outer Join [sal].[vFacComPayTypeDays] f On f.IdStr=
				Right('00'+Convert(varchar(2),a.PayTypeID),2)+
				Right('000'+Convert(varchar(3),a.DaysDue),3)+
				Convert(char(1),a.FDiscount)
			Left Outer Join [sal].[vFacComPayTypes] g On a.PayTypeID=g.PayTypeID
			Left Outer Join [sal].[vFacComPayMeths] h On a.PayMethID=h.PayMethID
			Left Outer Join [sal].[vFacComDaysDue] i On a.DaysDue=i.DaysDue
			Left Outer Join [sal].[vFacComFDiscount] j On Convert(int,a.FDiscount)=j.FDiscount
			Left Outer Join [sal].[PricesList] k On a.PListID=k.PListID
			Left Outer Join [256DRO].[sal].[Payments] y On a.CustomerID=y.CustomerID
			Left Outer Join [256DRO].[fin].[CheckTBook] z On y.DocID=z.DocIDI
				and z.DocIDO=0 and z.StdID<>'R'
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.CustomerID In 
					(Select EntityID From [sal].[vInvTypesEnt] Where InvTypeID=@InvTypeID)
					 or (@InvTypeID=100 and b.Name Is Null))
				and (@CustTypeID=0 or @CustTypeID=a.CustTypeID or (@CustTypeID=100 and d.Name Is Null))
				and (@SPersonID=0 or @SPersonID=a.SPersonID or (@SPersonID=100 and c.Name Is Null))
				and (@FilComID='' or @FilComID=
					Right('00'+Convert(varchar(2),a.PayTypeID),2)+
					Right('00'+Convert(varchar(2),a.PayMethID),2)+
					Right('000'+Convert(varchar(3),a.DaysDue),3)+
					Convert(char(1),a.FDiscount)+
					Right('00'+Convert(varchar(2),a.PListID),2))
				and (@FilPayID='' or @FilPayID=
					Right('00'+Convert(varchar(2),a.PayTypeID),2)+
					Right('000'+Convert(varchar(3),a.DaysDue),3)+
					Convert(char(1),a.FDiscount))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID)
				and (@PayMethID=0 or @PayMethID=a.PayMethID)
				and (@DaysDue='' or Convert(int,@DaysDue)=a.DaysDue)
				and (@FDiscount='' or Convert(bit,@FDiscount)=a.FDiscount)
				and (@PListID=0 or @PListID=a.PListID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.Enabled=1
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
			Group By a.CustomerID,a.Name,a.Active,a.DaysBud,
				a.CityID,a.CityName,a.ProvCode,a.ProvinceID,a.ProvinceName,
				a.InvTypeID,a.SPersonID,a.CustTypeID,a.UtiLic,
				a.PayTypeID,a.PayMethID,a.DaysDue,a.FDiscount,a.PListID,
				a.LimCredInv,a.LimCredDay,b.Name,c.Name,d.Name,e.Name,
				f.Name,g.Name,h.Name,i.Name,j.Name,k.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepCustomersGen]
(
	@Filter int,
	@InvTypeID tinyint,@GroupID tinyint,
	@SPersonID int,@CustTypeID tinyint,
	@ProvinceID int,@CityID int,
	@SManagerID int,@AManagerID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.TaxName,a.DaysBud,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Note,a.NoteInv,
			a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.OwnChecks,a.FCE,
			a.CustTypeID,CustTypeName=isnull(b.Name,''),a.PostalCode,
			a.CityID,a.CityName,a.CityPostalCode,
			a.ProvCode,a.ProvinceName,
			a.IvaID,IvaName=isnull(e.Name,''),a.Cuit,a.UtiLic,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,''),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,''),
			a.SManagerID,SManagerName=isnull(w.UserName,''),
			a.AManagerID,AManagerName=isnull(x.UserName,''),
			a.PayTypeID,a.PayTypeName,a.PayMethID,a.PayMethName,a.DaysVal,
			a.DaysDue,a.DiscDue,a.DaysFin,a.DiscFin,
			a.Discount1,a.Discount2,a.DiscountG,a.FDiscount,
			a.AccDeuID,a.AccDeuName,a.AccAcrID,a.AccAcrName,
			a.SPersonID,a.PerSale,a.PerPaid,SPersonName=isnull(c.Name,''),
			a.Discount3,a.Discount4,a.PListID,PListName=isnull(y.Name,'')
			From [sal].[vCustomers] a
			Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
			Left Outer Join [sal].[SalesPersons] c On a.SPersonID=c.SPersonID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[GciasRegimenes] g On a.GciaTypeID=g.GciaTypeID
			Left Outer Join [dbo].[Users] w On a.SManagerID=w.UserID
			Left Outer Join [dbo].[Users] x On a.AManagerID=x.UserID
			Left Outer Join [sal].[PricesList] y On a.PListID=y.PListID
			Left Outer Join [sal].[InvTypes] h On a.InvTypeID=h.InvTypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.CustomerID In 
					(Select EntityID From [sal].[vInvTypesEnt] Where InvTypeID=@InvTypeID)
					 or (@InvTypeID=100 and h.Name Is Null))
				and (@CustTypeID=0 or @CustTypeID=a.CustTypeID or (@CustTypeID=100 and b.Name Is Null))
				and (@SPersonID=0 or @SPersonID=a.SPersonID or (@SPersonID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and a.CityName=''))
				and (@ProvinceID=0 or @ProvinceID=a.ProvinceID or (@ProvinceID=100 and a.ProvinceName=''))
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


Create Or Alter Procedure [sal].[uspGetCustomers]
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

Create Or Alter Procedure [sal].[uspGetCrudCustomers] 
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
			taxname,cuit,ivaid,gciatypeid,gciainsc,ingbtypeid,ingbinsc,
			addressstreet,addressnumber,addressfloor,addressnote,
			postalcode,cityid,cityname,citypostalcode,provcode,provincename,email,
			phone,fax,contact,note,upduser,upddate,creuser,credate,ownchecks,fce,
			noteinv,custpayid,custpayname,daysbud,
			limcredctr,limcredinv,limcredval,limcredday,gendaystol,ivaname,paytypename,paymethname,
			invprod,invtypeid,smanagerid,amanagerid,
			paytypeid,paytypename,paymethid,paymethname,daysdue,
			accdeuid,accdeuname,accacrid,accacrname,
			spersonid,persale,perpaid,utilic,datadic'			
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

Create Or Alter Procedure [sal].[uspAddCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSubAccounts varchar(100),@XmlPathAdmDocs varchar(100),
	@XmlPathFacTypes varchar(100),@XmlPathPercepcionesIB varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathEmails varchar(100),
	@XmlPathAgents varchar(100),@XmlPathBusinessAgents varchar(100),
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
				(Name,Active,AdmDoc,CustTypeID,OwnChecks,FCE,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Note,CustPayID,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,InvProd,
					DaysBud,NoteInv,SManagerID,AManagerID,CreUser,
					PayTypeID,UtiLic)
				Select Name,Active,AdmDoc,CustTypeID,OwnChecks,FCE,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Note,CustPayID,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,InvProd,
					DaysBud,NoteInv,SManagerID,AManagerID,@UserLog,0,UtiLic
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,TaxName varchar(50),
						Cuit char(11),IvaID tinyint,
						GciaTypeID int,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						OwnChecks bit,FCE bit,DaysBud int,
						AddressStreet varchar(80),CustPayID int,
						AddressNumber varchar(10),UtiLic money,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),
						InvProd bit,Contact varchar(200),
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						NoteInv varchar(250),SManagerID int,AManagerID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudSubAccounts] @XmlPathSubAccounts,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypesEnt] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [gen].[uspUpdCrudEmailsCust] @XmlPathEmails,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudAgentsCust] @XmlPathAgents,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [sal].[uspUpdCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathSubAccounts varchar(100),@XmlPathAdmDocs varchar(100),
	@XmlPathFacTypes varchar(100),@XmlPathPercepcionesIB varchar(100),
	@XmlPathTaxes varchar(100),@XmlPathEmails varchar(100),
	@XmlPathAgents varchar(100),@XmlPathBusinessAgents varchar(100),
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
					CustTypeID=x.CustTypeID,
					TaxName=x.TaxName,Cuit=x.Cuit,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Note=x.Note,OwnChecks=x.OwnChecks,FCE=x.FCE,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					DaysBud=x.DaysBud,NoteInv=x.NoteInv,
					SManagerID=x.SManagerID,AManagerID=x.AManagerID,
					CustPayID=x.CustPayID,UtiLic=x.UtiLic,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,TaxName varchar(50),
						Cuit char(11),IvaID tinyint,
						GciaTypeID int,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AddressStreet varchar(80),DaysFin int,
						AddressNumber varchar(10),DaysDue int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						OwnChecks bit,FCE bit,DaysBud int,UtiLic money,
						PostalCode char(8),Email varchar(200),CustPayID int,
						Phone varchar(200),Fax varchar(200),Contact varchar(200),
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						NoteInv varchar(250),SManagerID int,AManagerID int) x
				Where a.CustomerID=x.CustomerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select CustomerID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustomerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudSubAccounts] @XmlPathSubAccounts,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypesEnt] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [gen].[uspUpdCrudEmailsCust] @XmlPathEmails,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudAgentsCust] @XmlPathAgents,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [sal].[uspUpdDocsCustomers]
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
					CustTypeID=x.CustTypeID,
					Cuit=x.Cuit,OwnChecks=x.OwnChecks,FCE=x.FCE,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,Phone=x.Phone,
					CityID=x.CityID,PostalCode=x.PostalCode,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					CustPayID=x.CustPayID,UtiLic=x.UtiLic,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,
						CustTypeID tinyint,Cuit char(11),IvaID tinyint,CustPayID int,
						GciaTypeID int,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),OwnChecks bit,FCE bit,
						AddressStreet varchar(80),
						AddressNumber varchar(10),UtiLic money,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Phone varchar(200),
						LimCredCtr bit,LimCredInv money,
						LimCredVal money,LimCredDay int) x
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

Create Or Alter Procedure [sal].[uspDelCrudCustomers] 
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

Create Or Alter Procedure [sal].[uspActCrudCustomers] 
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

Create Or Alter Procedure [sal].[uspGetCustomersDro]
(
	@SearchText varchar(100),@SearchByID bit,
	@UserLog varchar(20)
)
As
--Exec sal.uspGetCustomersDro '',0,'marcelo'
--Exec sal.uspGetCustomersDro 'SAN',0,'marcelo'
--Exec sal.uspGetCustomersDro '111',0,'marcelo'
--Exec sal.uspGetCustomersDro '30999003156',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.CustomerID,a.Name,b.provcode,
				cityname=b.name,a.active,a.phone,a.cuit,a.DaysBud
				From [sal].[vCustomers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where a.Enabled=1 and (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
		Else
			Begin
				If Len(@SearchText)<6
					Select a.CustomerID,a.Name,b.provcode,
						cityname=b.name,a.active,a.phone,a.cuit,a.DaysBud
						From [sal].[vCustomers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.CustomerID
							and a.Enabled=1
							and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
				Else
					Select a.CustomerID,a.Name,b.provcode,
						cityname=b.name,a.active,a.phone,a.cuit,a.DaysBud
						From [sal].[vCustomers] a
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


