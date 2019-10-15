IF EXISTS(SELECT 1 from sys.views where name='vFacTypes' and type='v')
	DROP VIEW [sal].[vFacTypes]
GO

Create View [sal].[vFacTypes]
As
	Select a.FacTypeID,a.Name,a.Active,a.Enabled,
		a.InvTypeID,InvTypeName=isnull(b.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		a.FacComID,a.FacComRO,a.FacAccID,a.FacAccRO,
		a.FacDocID,a.FacDocRO,a.FacSalID,a.FacSalRO,
		a.FacExtID,a.FacExtRO,
		c.PayTypeID,c.PayTypeName,c.PayMethID,c.PayMethName,c.DaysVal,
		c.DaysExp,c.DiscExp,c.DaysFin,c.DiscFin,
		c.FDiscount,c.DiscountG,c.Discount1,c.Discount2,
		d.ConceptoID,d.AccDeuID,d.AccDeuName,d.AccAcrID,d.AccAcrName,
		e.DocTypeID,e.NoteDoc,e.InvCopies,e.InvCopDif,
		f.SPersonID,f.PerSale,f.PerPaid
		From [sal].[FacTypes] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Left Outer Join [sal].[vFacCommercials] c On a.FacComID=c.FacComID
		Left Outer Join [sal].[vFacAccounting] d On a.FacAccID=d.FacAccID
		Left Outer Join [sal].[FacDocuments] e On a.FacDocID=e.FacDocID
		Left Outer Join [sal].[FacCommissions] f On a.FacSalID=f.FacSalID
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacCommercials' and type='v')
	DROP VIEW [sal].[vFacCommercials]
GO

Create View [sal].[vFacCommercials]
As
	Select a.FacComID,a.Name,a.PayTypeID,PayTypeName=isnull(b.Name,''),
		a.PayMethID,PayMethName=isnull(c.Name,''),a.DaysVal,
		a.DaysExp,a.DiscExp,a.DaysFin,a.DiscFin,a.FDiscount,a.DiscountG,
		a.Discount1,a.Discount2,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [sal].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Left Outer Join [acc].[PaymentMethods] c On a.PayMethID=c.PayMethID
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacAccounting' and type='v')
	DROP VIEW [sal].[vFacAccounting]
GO

Create View [sal].[vFacAccounting]
As
	Select a.FacAccID,a.Name,a.ConceptoID,
		a.AccDeuID,AccDeuName=isnull(b.Name,''),
		a.AccAcrID,AccAcrName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [sal].[FacAccounting] a
		Left Outer Join [acc].[Accounts] b On a.AccDeuID=b.AccountID
		Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacTypesDef' and type='v')
	DROP VIEW [sal].[vFacTypesDef]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEnt' and type='v')
	DROP VIEW [sal].[vFacTypesEnt]
GO

Create View [sal].[vFacTypesEnt]
As
	Select a.EntityID,a.FacTypeID,a.FacItemID,
		a.Description,a.Active,a.IsDefault,
		a.FacComID,b.FacComRO,a.FacAccID,b.FacAccRO,
		a.FacDocID,b.FacDocRO,a.FacSalID,b.FacSalRO,
		a.FacExtID,b.FacExtRO,
		a.OrdNum,b.Name,b.Enabled,
		b.InvTypeID,InvTypeName=isnull(c.Name,''),
		b.UpdUser,b.UpdDate,b.CreUser,b.CreDate,
		d.PayTypeID,d.PayTypeName,d.PayMethID,d.PayMethName,d.DaysVal,
		d.DaysExp,d.DiscExp,d.DaysFin,d.DiscFin,
		d.FDiscount,d.DiscountG,d.Discount1,d.Discount2,
		e.AccDeuID,e.AccDeuName,e.AccAcrID,e.AccAcrName,
		f.SPersonID,f.PerSale,f.PerPaid
		From [sal].[FacTypesEnt] a
		Left Outer Join  [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
		Left Outer Join [sal].[vFacCommercials] d On a.FacComID=d.FacComID
		Left Outer Join [sal].[vFacAccounting] e On a.FacAccID=e.FacAccID
		Left Outer Join [sal].[FacCommissions] f On a.FacSalID=f.FacSalID
GO

Create View [sal].[vFacTypesDef]
As
	Select EntityID,FacTypeID,Description
	From (
	Select a.EntityID,a.FacTypeID,a.Description,
		row_number() over (partition by a.EntityID Order By a.IsDefault Desc,a.Active Desc,a.OrdNum) RowNum
		From [sal].[FacTypesEnt] a
		Group By a.EntityID,a.FacTypeID,a.Description,a.IsDefault,a.Active,a.OrdNum) x
	Where x.RowNum=1
GO