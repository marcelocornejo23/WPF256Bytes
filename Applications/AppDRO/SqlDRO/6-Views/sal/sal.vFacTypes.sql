IF EXISTS(SELECT 1 from sys.views where name='vFacTypes' and type='v')
	DROP VIEW [sal].[vFacTypes]
GO

Create View [sal].[vFacTypes]
As
	Select a.FacTypeID,a.name,a.active,a.enabled,a.InvTypeID,
		a.AccAcrID,AccAcrName=isnull(b.name,''),
		a.DatDefault,a.DocTypeID,a.StockID,a.CustInvID,a.CustPayID,a.NoteInv,a.NoteDoc,
		a.RemCopies,a.InvCopies,a.RemCopDif,a.InvCopDif,a.TemplateID,
		a.PayTypeID,a.DaysExp,a.paymethid,a.daysval,
		a.Discount1,a.Discount2,a.DiscFinc,a.FinPrice,a.PListID,a.LimCredCtr,
		a.SignDispatchNotes,a.FixPrice,a.DecPrice,a.PurTypeID,a.DruPrice,a.UniPrice,a.UtiPrice,
		a.EnabledPBase,a.EnabledDisc1,a.EnabledDisc2,a.EnabledPrice,a.EnabledPCost,
		a.EnabledPUtil,a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[FacTypes] a
		Left Outer Join [acc].[Accounts] b On a.AccAcrID=b.AccountID
GO
