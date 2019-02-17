IF EXISTS(SELECT 1 from sys.views where name='vInvTypeSupp' and type='v')
	DROP VIEW [pur].[vInvTypeSupp]
GO

Create View [pur].[vInvTypeSupp]
As
	Select b.InvTypeID,a.SupplierID
		From [pur].[FacTypeSupp] a
		Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.SupplierID
GO
