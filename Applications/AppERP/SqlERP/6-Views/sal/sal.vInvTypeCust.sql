IF EXISTS(SELECT 1 from sys.views where name='vInvTypeCust' and type='v')
	DROP VIEW [sal].[vInvTypeCust]
GO

Create View [sal].[vInvTypeCust]
As
	Select b.InvTypeID,a.CustomerID
		From [sal].[FacTypeCust] a
		Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.CustomerID
GO