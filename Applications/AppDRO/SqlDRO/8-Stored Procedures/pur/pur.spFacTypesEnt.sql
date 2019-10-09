IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacTypesEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacTypesEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetInvTypeEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetInvTypeEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEnt]	
GO

Create Procedure [pur].[uspGetInvTypeEnt] 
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
				From [pur].[InvTypes] a
		Else
			Select a.EntityID,b.InvTypeID,Name=isnull(c.Name,''),c.Active
				From [pur].[FacTypesEnt] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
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

Create Procedure [pur].[uspGetFacTypesEnt] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select EntityID=0,a.FacTypeID,a.Name,
				a.InvTypeID,InvTypeName=isnull(b.Name,''),
				a.Active,IsDefault=0,OrdNum=0,
				FacComID=0,PayTypeID=0,PayMethID=0,DaysVal=0,
				DaysExp=0,DiscExp=0,DaysFin=0,DiscFin=0,
				FDiscount=0,DiscountG=0,
				Discount1=0,Discount2=0,
				AccAcrID='',AccAcrName='',GciaTypeID=0,GciaTypeName='',
				StockID=1,TemplateID=0,DecPrice=2,UniPrice=0,
				Discount3=0,Discount4=0
				From [pur].[FacTypes] a
				Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.EntityID,a.FacTypeID,
				Name=case when a.Description<>'' then a.Description else isnull(b.Name,'') end,
				InvTypeID=isnull(b.InvTypeID,0),InvTypeName=isnull(b.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum,
				a.FacComID,d.PayTypeID,d.PayMethID,d.DaysVal,
				d.DaysExp,d.DiscExp,d.DaysFin,d.DiscFin,
				d.FDiscount,d.DiscountG,
				d.Discount1,d.Discount2,
				a.FacAccID,AccAcrID=case when e.AccAcrID='' then z.AccAcrID else e.AccAcrID end,
				AccAcrName=isnull(j.Name,''),
				GciaTypeID=case when e.GciaTypeID=0 then z.GciaTypeID else e.GciaTypeID end,
				GciaTypeName=isnull(k.Name,''),
				b.StockID,b.TemplateID,b.DecPrice,b.UniPrice,
				d.Discount3,d.Discount4
				From [pur].[FacTypesEnt] a
				Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [pur].[FacCommercials] d On a.FacComID=d.FacComID
				Left Outer Join [pur].[FacAccounting] e On a.FacAccID=e.FacAccID
				Left Outer Join [pur].[Suppliers] z On z.SupplierID=@EntityID
				Left Outer Join [acc].[Accounts] j
					On case when e.AccAcrID='' then z.AccAcrID else e.AccAcrID end=j.AccountID
				Left Outer Join [acc].[GciasRegimenes] k
					On case when e.GciaTypeID=0 then z.GciaTypeID else e.GciaTypeID end=k.GciaTypeID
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

Create Procedure [pur].[uspGetCrudFacTypesEnt] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.EntityID,a.FacTypeID,FacTypeName=isnull(b.Name,''),a.Description,
			Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
			a.IsDefault,a.OrdNum,b.InvTypeID,
			b.FacComID,d.PayTypeID,d.PayMethID,d.DaysVal,d.DaysExp,d.DiscExp,
			d.DaysFin,d.DiscFin,d.FDiscount,d.DiscountG,
			d.Discount1,d.Discount2,
			b.FacAccID,e.GciaTypeID,e.AccAcrID,AccAcrName=isnull(j.Name,''),
			b.StockID,b.TemplateID,b.DecPrice,b.UniPrice,
			d.Discount3,d.Discount4
			From [pur].[FacTypesEnt] a
			Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
			Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
			Left Outer Join [pur].[FacCommercials] d On b.FacComID=d.FacComID
			Left Outer Join [pur].[FacAccounting] e On b.FacAccID=e.FacAccID
			Left Outer Join [acc].[Accounts] j On e.AccAcrID=J.AccountID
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

Create Procedure [pur].[uspUpdCrudFacTypesEnt]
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
			Exec [pur].[uspUpdCrudFacCommercialsEnt] @XmlPath,@XmlCollection,@UserLog
			Exec [pur].[uspUpdCrudFacAccountingEnt] @XmlPath,@XmlCollection,@UserLog
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [pur].[FacTypesEnt] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30)) x
					 On a.FacTypeID=x.FacTypeID
						and a.Description=x.Description
				Where a.EntityID=@EntityID and x.FacTypeID Is Null
			Update [pur].[FacTypesEnt]
				Set Description=x.Description,Active=x.Active,IsDefault=x.IsDefault,
					OrdNum=x.OrdNum,UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[FacTypesEnt] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30),
						Active bit,IsDefault bit,OrdNum tinyint) x
				Where a.EntityID=@EntityID and a.FacTypeID=x.FacTypeID
			Insert Into [pur].[FacTypesEnt]
				(EntityID,FacTypeID,Description,Active,IsDefault,OrdNum,UpdUser)
				Select @EntityID,x.FacTypeID,x.Description,x.Active,x.IsDefault,
					x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30),
						Active bit,IsDefault bit,OrdNum tinyint) x
					Left Outer Join [pur].[FacTypesEnt] y On 
						@EntityID=y.EntityID and x.FacTypeID=y.FacTypeID
							and x.Description=y.Description
					Where y.EntityID Is Null
			Update [pur].[FacTypesEnt]
				Set FacComID=isnull(b.FacComID,0),FacAccID=isnull(c.FacAccID,0)
				From [pur].[FacTypesEnt] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Description varchar(30),
						PayTypeID int,PayMethID int,DaysVal int,
						DaysExp int,DiscExp smallmoney,
						DaysFin int,DiscFin smallmoney,
						FDiscount bit,DiscountG smallmoney,
						Discount1 smallmoney,Discount2 smallmoney,
						GciaTypeID int,AccAcrID char(7),
						Discount3 smallmoney,Discount4 smallmoney) x
				Left Outer Join [pur].[FacCommercials] b On x.PayTypeID=b.PayTypeID
					and x.PayMethID=b.PayMethID and x.DaysVal=b.DaysVal
					and x.DaysExp=b.DaysExp and x.DiscExp=b.DiscExp
					and x.DaysFin=b.DaysFin and x.DiscFin=b.DiscFin
					and x.FDiscount=b.FDiscount and x.DiscountG=b.DiscountG
					and x.Discount1=b.Discount1 and x.Discount2=b.Discount2
					and x.Discount3=b.Discount3 and x.Discount4=b.Discount4
				Left Outer Join [pur].[FacAccounting] c On x.GciaTypeID=c.GciaTypeID
					and x.AccAcrID=c.AccAcrID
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
