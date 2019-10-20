IF EXISTS(SELECT 1 from sys.views where name='vFacCommercials' and type='v')
	DROP VIEW [sal].[vFacCommercials]
IF EXISTS(SELECT 1 from sys.views where name='vFacAccounting' and type='v')
	DROP VIEW [sal].[vFacAccounting]
GO

Create View [sal].[vFacCommercials]
As
	Select a.FacComID,
		a.PayTypeID,PayTypeName=isnull(b.Name,''),
		a.PayMethID,PayMethName=isnull(c.Name,''),a.DaysVal,
		a.DaysExp,a.DiscExp,a.DaysFin,a.DiscFin,a.FDiscount,a.DiscountG,
		a.Discount1,a.Discount2,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [sal].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Left Outer Join [acc].[PaymentMethods] c On a.PayMethID=c.PayMethID
GO

Create View [sal].[vFacAccounting]
As
	Select a.FacAccID,
		a.ConceptoID,
		a.AccDeuID,AccDeuName=isnull(b.Name,''),
		a.AccAcrID,AccAcrName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [sal].[FacAccounting] a
		Left Outer Join [acc].[Accounts] b On a.AccDeuID=b.AccountID
		Left Outer Join [acc].[Accounts] c On a.AccAcrID=c.AccountID
GO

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

IF EXISTS(SELECT 1 from sys.views where name='vFacComPayTypeMethDays' and type='v')
	DROP VIEW [sal].[vFacComPayTypeMethDays]
IF EXISTS(SELECT 1 from sys.views where name='vFacComPayTypeDays' and type='v')
	DROP VIEW [sal].[vFacComPayTypeDays]
IF EXISTS(SELECT 1 from sys.views where name='vFacComDaysExp' and type='v')
	DROP VIEW [sal].[vFacComDaysExp]
IF EXISTS(SELECT 1 from sys.views where name='vFacComPayTypes' and type='v')
	DROP VIEW [sal].[vFacComPayTypes]
IF EXISTS(SELECT 1 from sys.views where name='vFacComPayMeths' and type='v')
	DROP VIEW [sal].[vFacComPayMeths]
IF EXISTS(SELECT 1 from sys.views where name='vFacComFDiscount' and type='v')
	DROP VIEW [sal].[vFacComFDiscount]
GO

Create View [sal].[vFacComPayTypeMethDays]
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
		From [sal].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Left Outer Join [acc].[PaymentMethods] c On a.PayMethID=c.PayMethID
		Group By a.PayTypeID,a.PayMethID,a.DaysExp,b.Name,c.Name
GO

Create View [sal].[vFacComPayTypeDays]
As
	Select IdStr=Right('00'+Convert(varchar(2),a.PayTypeID),2)+
		Right('00'+Convert(varchar(3),a.DaysExp),3),
		Name=rtrim(isnull(b.Name,'SIN DEFINIR'))+
		' - VTO: '+str(a.DaysExp,3)+' DIAS',
		a.PayTypeID,a.DaysExp,PayTypeName=isnull(b.Name,'SIN DEFINIR')
		From [sal].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Group By a.PayTypeID,a.DaysExp,b.Name
GO

Create View [sal].[vFacComDaysExp]
As
	Select a.DaysExp,
		Name='PLAZO: '+str(a.DaysExp,3)+' DIAS'
		From [sal].[FacCommercials] a
		Group By a.DaysExp
GO

Create View [sal].[vFacComPayTypes]
As
	Select a.PayTypeID,
		Name=case when rtrim(b.Name)='' then 'SIN DEFINIR' else + rtrim(b.Name) end
		From [sal].[FacCommercials] a
		Left Outer Join [acc].[PaymentTypes] b On a.PayTypeID=b.PayTypeID
		Group By a.PayTypeID,b.Name
GO

Create View [sal].[vFacComPayMeths]
As
	Select a.PayMethID,
		Name=case when rtrim(b.Name)='' then 'SIN DEFINIR' else + rtrim(b.Name) end
		From [sal].[FacCommercials] a
		Left Outer Join [acc].[PaymentMethods] b On a.PayMethID=b.PayMethID
		Group By a.PayMethID,b.Name
GO

Create View [sal].[vFacComFDiscount]
As
	Select IdInt=case when a.FDiscount=0 then 1 else 0 end,
		Name='DESCUENTO FINANCIERO: '+
		case when a.FDiscount=1 then '(SI)' else '(NO)' end,
		a.FDiscount
		From [sal].[FacCommercials] a
		Group By a.FDiscount
GO



