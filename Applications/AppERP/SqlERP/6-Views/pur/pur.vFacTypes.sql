IF EXISTS(SELECT 1 from sys.views where name='vFacAccounting' and type='v')
	DROP VIEW [pur].[vFacAccounting]
IF EXISTS(SELECT 1 from sys.views where name='vFacCommercials' and type='v')
	DROP VIEW [pur].[vFacCommercials]
GO

Create View [pur].[vFacAccounting]
As
	Select a.FacAccID,
		a.GciaTypeID,GciaTypeName=isnull(d.Name,''),
		a.AccDeuID,AccDeuName=isnull(b.Name,''),
		a.AccAcrID,AccAcrName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[FacAccounting] a
		Left Outer Join [acc].[Accounts] b On a.AccDeuID=b.AccountID
		Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
		Left Outer Join [acc].[GciasRegimenes] d On a.GciaTypeID=d.GciaTypeID
GO

Create View [pur].[vFacCommercials]
As
	Select a.FacComID,
		a.PayTypeID,PayTypeName=isnull(b.Name,''),
		a.PayMethID,PayMethName=isnull(c.Name,''),a.DaysVal,
		a.DaysExp,a.DiscExp,a.DaysFin,a.DiscFin,a.FDiscount,a.DiscountG,
		a.Discount1,a.Discount2,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Left Outer Join [acc].[PaymentMethods] c On a.PayMethID=c.PayMethID
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacTypes' and type='v')
	DROP VIEW [pur].[vFacTypes]
GO

Create View [pur].[vFacTypes]
As
	Select a.FacTypeID,a.Name,a.Active,a.Enabled,
		a.InvTypeID,InvTypeName=isnull(b.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		a.FacComID,a.FacComRO,a.FacAccID,a.FacAccRO,a.FacExtID,a.FacExtRO,
		c.PayTypeID,c.PayTypeName,c.PayMethID,c.PayMethName,c.DaysVal,
		c.DaysExp,c.DiscExp,c.DaysFin,c.DiscFin,
		c.FDiscount,c.DiscountG,c.Discount1,c.Discount2,
		d.GciaTypeID,d.GciaTypeName,
		d.AccDeuID,d.AccDeuName,d.AccAcrID,d.AccAcrName
		From [pur].[FacTypes] a
		Left Outer Join [pur].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Left Outer Join [pur].[vFacCommercials] c On a.FacComID=c.FacComID
		Left Outer Join [pur].[vFacAccounting] d On a.FacAccID=d.FacAccID
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacTypesDef' and type='v')
	DROP VIEW [pur].[vFacTypesDef]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEnt' and type='v')
	DROP VIEW [pur].[vFacTypesEnt]
GO

Create View [pur].[vFacTypesEnt]
As
	Select a.EntityID,a.FacTypeID,a.FacItemID,a.Description,a.Active,a.IsDefault,
		a.FacComID,b.FacComRO,a.FacAccID,b.FacAccRO,a.FacExtID,b.FacExtRO,
		a.OrdNum,b.Name,b.Enabled,
		b.InvTypeID,InvTypeName=isnull(c.Name,''),
		b.UpdUser,b.UpdDate,b.CreUser,b.CreDate,
		d.PayTypeID,d.PayTypeName,d.PayMethID,d.PayMethName,d.DaysVal,
		d.DaysExp,d.DiscExp,d.DaysFin,d.DiscFin,
		d.FDiscount,d.DiscountG,d.Discount1,d.Discount2,
		e.GciaTypeID,e.GciaTypeName,
		e.AccDeuID,e.AccDeuName,e.AccAcrID,e.AccAcrName
		From [pur].[FacTypesEnt] a
		Left Outer Join  [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Left Outer Join [pur].[InvTypes] c On b.InvTypeID=c.InvTypeID
		Left Outer Join [pur].[vFacCommercials] d On a.FacComID=d.FacComID
		Left Outer Join [pur].[vFacAccounting] e On a.FacAccID=e.FacAccID
GO

Create View [pur].[vFacTypesDef]
As
	Select EntityID,FacTypeID,Description
	From (
	Select a.EntityID,a.FacTypeID,a.Description,
		row_number() over (partition by a.EntityID Order By a.IsDefault Desc,a.Active Desc,a.OrdNum) RowNum
		From [pur].[FacTypesEnt] a
		Group By a.EntityID,a.FacTypeID,a.Description,a.IsDefault,a.Active,a.OrdNum) x
	Where x.RowNum=1
GO


IF EXISTS(SELECT 1 from sys.views where name='vFacComPayTypeMethDays' and type='v')
	DROP VIEW [pur].[vFacComPayTypeMethDays]
IF EXISTS(SELECT 1 from sys.views where name='vFacComPayTypeDays' and type='v')
	DROP VIEW [pur].[vFacComPayTypeDays]
IF EXISTS(SELECT 1 from sys.views where name='vFacComDaysExp' and type='v')
	DROP VIEW [pur].[vFacComDaysExp]
IF EXISTS(SELECT 1 from sys.views where name='vFacComPayTypes' and type='v')
	DROP VIEW [pur].[vFacComPayTypes]
IF EXISTS(SELECT 1 from sys.views where name='vFacComPayMeths' and type='v')
	DROP VIEW [pur].[vFacComPayMeths]
IF EXISTS(SELECT 1 from sys.views where name='vFacComFDiscount' and type='v')
	DROP VIEW [pur].[vFacComFDiscount]
GO

Create View [pur].[vFacComPayTypeMethDays]
As
	Select IdStr=Right('00'+Convert(varchar(2),a.PayTypeID),2)+
		Right('00'+Convert(varchar(2),a.PayMethID),2)+
		Right('00'+Convert(varchar(3),a.DaysExp),3),
		Name=rtrim(isnull(b.Name,'SIN DEFINIR'))+
		' - VTO: '+str(a.DaysExp,3)+' DIAS'+
		' - '+isnull(c.Name,''),
		a.PayTypeID,a.PayMethID,a.DaysExp,
		PayTypeName=isnull(b.Name,'SIN DEFINIR'),
		PayMethName=isnull(c.Name,'SIN DEFINIR')
		From [pur].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Left Outer Join [acc].[PaymentMethods] c On a.PayMethID=c.PayMethID
		Group By a.PayTypeID,a.PayMethID,a.DaysExp,b.Name,c.Name
GO

Create View [pur].[vFacComPayTypeDays]
As
	Select IdStr=Right('00'+Convert(varchar(2),a.PayTypeID),2)+
		Right('00'+Convert(varchar(3),a.DaysExp),3),
		Name=rtrim(isnull(b.Name,'SIN DEFINIR'))+
		' - VTO: '+str(a.DaysExp,3)+' DIAS',
		a.PayTypeID,a.DaysExp,PayTypeName=isnull(b.Name,'SIN DEFINIR')
		From [pur].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Group By a.PayTypeID,a.DaysExp,b.Name
GO

Create View [pur].[vFacComDaysExp]
As
	Select a.DaysExp,
		Name='PLAZO: '+str(a.DaysExp,3)+' DIAS'
		From [pur].[FacCommercials] a
		Group By a.DaysExp
GO

Create View [pur].[vFacComPayTypes]
As
	Select a.PayTypeID,
		Name=case when rtrim(b.Name)='' then 'SIN DEFINIR' else + rtrim(b.Name) end
		From [pur].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Group By a.PayTypeID,b.Name
GO

Create View [pur].[vFacComPayMeths]
As
	Select a.PayMethID,
		Name=case when rtrim(b.Name)='' then 'SIN DEFINIR' else + rtrim(b.Name) end
		From [pur].[FacCommercials] a
		Left Outer Join [acc].[PaymentMethods] b On a.PayMethID=b.PayMethID
		Group By a.PayMethID,b.Name
GO

Create View [pur].[vFacComFDiscount]
As
	Select IdInt=case when a.FDiscount=0 then 1 else 0 end,
		Name='DESCUENTO FINANCIERO: '+
		case when a.FDiscount=1 then '(SI)' else '(NO)' end,
		a.FDiscount
		From [pur].[FacCommercials] a
		Group By a.FDiscount
GO


