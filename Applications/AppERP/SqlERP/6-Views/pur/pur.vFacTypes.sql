IF EXISTS(SELECT 1 from sys.views where name='vFacTypes' and type='v')
	DROP VIEW [pur].[vFacTypes]
GO

Create View [pur].[vFacTypes]
As
	Select a.FacTypeID,a.Name,a.Active,a.Enabled,
		a.InvTypeID,InvTypeName=isnull(b.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		a.FacComID,a.FacAccID,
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

IF EXISTS(SELECT 1 from sys.views where name='vFacCommercials' and type='v')
	DROP VIEW [pur].[vFacCommercials]
GO

Create View [pur].[vFacCommercials]
As
	Select a.FacComID,a.Name,a.PayTypeID,PayTypeName=isnull(b.Name,''),
		a.PayMethID,PayMethName=isnull(c.Name,''),a.DaysVal,
		a.DaysExp,a.DiscExp,a.DaysFin,a.DiscFin,a.FDiscount,a.DiscountG,
		a.Discount1,a.Discount2,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Left Outer Join [acc].[PaymentMethods] c On a.PayMethID=c.PayMethID
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacAccounting' and type='v')
	DROP VIEW [pur].[vFacAccounting]
GO

Create View [pur].[vFacAccounting]
As
	Select a.FacAccID,a.Name,
		a.GciaTypeID,GciaTypeName=isnull(d.Name,''),
		a.AccDeuID,AccDeuName=isnull(b.Name,''),
		a.AccAcrID,AccAcrName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[FacAccounting] a
		Left Outer Join [acc].[Accounts] b On a.AccDeuID=b.AccountID
		Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
		Left Outer Join [acc].[GciasRegimenes] d On a.GciaTypeID=d.GciaTypeID
GO


