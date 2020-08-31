IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypesEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypesEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetInvTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetInvTypesEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEnt]	
GO

Create Or Alter Procedure [sal].[uspGetInvTypesEnt] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select EntityID=0,a.InvTypeID,a.Name,a.Active
				From [sal].[InvTypes] a
		Else
			Select a.EntityID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [sal].[FacTypesEnt] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Where a.EntityID=@EntityID
				Group By a.EntityID,b.InvTypeID,c.Name,c.Active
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

Create Or Alter Procedure [sal].[uspGetFacTypesEnt] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select EntityID=0,a.FacTypeID,FacItemID=0,a.Name,
				a.InvTypeID,InvTypeName=isnull(b.Name,''),
				a.Active,IsDefault=0,OrdNum=0,
				FacComID=0,PayTypeID=0,PayMethID=0,DaysVal=0,
				PayTypeName='',PayMethName='',
				DaysDue=0,DiscDue=0,DaysFin=0,DiscFin=0,
				FDiscount=0,DiscountG=0,
				Discount1=0,Discount2=0,
				FacAccID=0,ConceptoID=0,AccDeuID=0,AccDeuName='',
				AccAcrID='',AccAcrName='',
				FacDocID=0,DocTypeID=0,NoteDoc='',InvCopies=0,InvCopDif=0,
				FacSalID=0,SPersonID=0,PerSale=0,PerPaid=0,
				StockID=1,CustInvID=0,CustPayID=0,TemplateID=0,
				DecPrice=2,UniPrice=0,FixPrice=0,PurTypeID=0,
				Discount3=0,Discount4=0,PListID=0,
				RemCopies=0,RemCopDif=0,FinPrice=0
				From [sal].[FacTypes] a
				Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.EntityID,a.FacTypeID,a.FacItemID,
				Name=case when a.Description<>'' then a.Description else isnull(b.Name,'') end,
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(b.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum,
				a.FacComID,d.PayTypeID,d.PayMethID,d.DaysVal,
				d.PayTypeName,d.PayMethName,
				d.DaysDue,d.DiscDue,d.DaysFin,d.DiscFin,
				d.FDiscount,d.DiscountG,
				d.Discount1,d.Discount2,
				a.FacAccID,e.ConceptoID,e.AccDeuID,e.AccDeuName,
				AccAcrID=case when e.AccAcrID='' then y.AccVtaID else e.AccAcrID end,
				AccAcrName=case when e.AccAcrID='' then isnull(z.Name,'') else e.AccAcrName end,
				a.FacDocID,f.DocTypeID,f.NoteDoc,f.InvCopies,f.InvCopDif,
				a.FacSalID,g.SPersonID,g.PerSale,g.PerPaid,
				b.StockID,b.CustInvID,b.CustPayID,b.TemplateID,
				b.DecPrice,b.UniPrice,b.FixPrice,b.PurTypeID,
				d.Discount3,d.Discount4,d.PListID,
				f.RemCopies,f.RemCopDif,f.FinPrice
				From [sal].[FacTypesEnt] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [sal].[vFacCommercials] d On a.FacComID=d.FacComID
				Left Outer Join [sal].[vFacAccounting] e On a.FacAccID=e.FacAccID
				Left Outer Join [sal].[FacDocuments] f On a.FacDocID=f.FacDocID
				Left Outer Join [sal].[FacCommissions] g On a.FacSalID=g.FacSalID
				Left Outer Join [sal].[Customers] w On w.CustomerID=@EntityID
				Left Outer Join [gen].[Cities] x On w.CityID=x.CityID
				Left Outer Join [acc].[ParIngBrutos] y On x.ProvinceID=y.ProvinceID
				Left Outer Join [acc].[Accounts] z On y.AccVtaID=z.AccountID
				Where a.EntityID=@EntityID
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

Create Or Alter Procedure [sal].[uspGetCrudFacTypesEnt] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.EntityID,a.FacTypeID,FacTypeName=isnull(b.Name,''),
			a.FacItemID,a.Description,
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
			a.IsDefault,a.OrdNum,b.InvTypeID,
			a.FacComID,b.FacComRO,d.PayTypeID,d.PayMethID,d.DaysVal,
			d.DaysDue,d.DiscDue,d.DaysFin,d.DiscFin,
			d.FDiscount,d.DiscountG,
			d.Discount1,d.Discount2,
			a.FacAccID,b.FacAccRO,e.ConceptoID,
			e.AccDeuID,e.AccDeuName,e.AccAcrID,e.AccAcrName,
			a.FacDocID,b.FacDocRO,f.DocTypeID,f.NoteDoc,f.InvCopies,f.InvCopDif,
			a.FacSalID,b.FacSalRO,g.SPersonID,g.PerSale,g.PerPaid,
			b.StockID,b.CustInvID,b.CustPayID,b.TemplateID,
			b.DecPrice,b.UniPrice,b.FixPrice,b.PurTypeID,
			d.Discount3,d.Discount4,d.PListID,
			f.RemCopies,f.RemCopDif,f.FinPrice
			From [sal].[FacTypesEnt] a
			Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
			Left Outer Join [sal].[FacCommercials] d On a.FacComID=d.FacComID
			Left Outer Join [sal].[vFacAccounting] e On a.FacAccID=e.FacAccID
			Left Outer Join [sal].[FacDocuments] f On a.FacDocID=f.FacDocID
			Left Outer Join [sal].[FacCommissions] g On a.FacSalID=g.FacSalID
			Where a.EntityID=@EntityID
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

Create Or Alter Procedure [sal].[uspUpdCrudFacTypesEnt]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Exec [sal].[uspUpdCrudFacCommercialsEnt] @XmlPath,@XmlCollection,@UserLog
			Exec [sal].[uspUpdCrudFacAccountingEnt] @XmlPath,@XmlCollection,@UserLog
			Exec [sal].[uspUpdCrudFacDocumentsEnt] @XmlPath,@XmlCollection,@UserLog
			Exec [sal].[uspUpdCrudFacCommissionsEnt] @XmlPath,@XmlCollection,@UserLog
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [sal].[FacTypesEnt] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30)) x
					 On a.FacTypeID=x.FacTypeID
						and a.Description=x.Description
				Where a.EntityID=@EntityID and x.FacTypeID Is Null
			Update [sal].[FacTypesEnt]
				Set Description=x.Description,Active=x.Active,IsDefault=x.IsDefault,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[FacTypesEnt] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,FacItemID int,Description varchar(30),
						Active bit,IsDefault bit,OrdNum int) x
				Where a.EntityID=@EntityID 
					and a.FacTypeID=x.FacTypeID and a.FacItemID=x.FacItemID
			Insert Into [sal].[FacTypesEnt]
				(EntityID,FacTypeID,Description,Active,IsDefault,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Description,x.Active,x.IsDefault,
					x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30),
						Active bit,IsDefault bit,OrdNum tinyint) x
					Left Outer Join [sal].[FacTypesEnt] y On 
						@EntityID=y.EntityID and x.FacTypeID=y.FacTypeID
							and x.Description=y.Description
					Where y.EntityID Is Null
			Update [sal].[FacTypesEnt]
				Set FacComID=isnull(b.FacComID,0),FacAccID=isnull(c.FacAccID,0),
					FacDocID=isnull(d.FacDocID,0),FacSalID=isnull(e.FacSalID,0)
				From [sal].[FacTypesEnt] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30),
						PayTypeID int,PayMethID int,DaysVal int,
						DaysDue int,DiscDue smallmoney,
						DaysFin int,DiscFin smallmoney,
						FDiscount bit,DiscountG smallmoney,
						Discount1 smallmoney,Discount2 smallmoney,
						ConceptoID int,AccDeuID char(7),AccAcrID char(7),
						DocTypeID int,NoteDoc varchar(250),
						InvCopies int,InvCopDif int,
						SPersonID int,PerSale smallmoney,PerPaid smallmoney,
						Discount3 smallmoney,Discount4 smallmoney,PListID int,
						RemCopies int,RemCopDif int,FinPrice bit) x
				Left Outer Join [sal].[FacCommercials] b On x.PayTypeID=b.PayTypeID
					and x.PayMethID=b.PayMethID and x.DaysVal=b.DaysVal
					and x.DaysDue=b.DaysDue and x.DiscDue=b.DiscDue
					and x.DaysFin=b.DaysFin and x.DiscFin=b.DiscFin
					and x.FDiscount=b.FDiscount and x.DiscountG=b.DiscountG
					and x.Discount1=b.Discount1 and x.Discount2=b.Discount2
					and x.Discount3=b.Discount3 and x.Discount4=b.Discount4
					and x.PListID=b.PListID
				Left Outer Join [sal].[FacAccounting] c On x.ConceptoID=c.ConceptoID
					and x.AccDeuID=c.AccDeuID
					and x.AccAcrID=c.AccAcrID
				Left Outer Join [sal].[FacDocuments] d On x.DocTypeID=d.DocTypeID
					and x.NoteDoc=d.NoteDoc 
					and x.InvCopies=d.InvCopies	and x.InvCopDif=d.InvCopDif
					and x.RemCopies=d.RemCopies and x.RemCopDif=d.RemCopDif
					and x.FinPrice=d.FinPrice
				Left Outer Join [sal].[FacCommissions] e On x.SPersonID=e.SPersonID
					and x.PerSale=e.PerSale and x.PerPaid=e.PerPaid
				Where a.EntityID=@EntityID 
					and a.FacTypeID=x.FacTypeID
					and a.Description=x.Description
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
