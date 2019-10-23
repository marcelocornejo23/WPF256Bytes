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
