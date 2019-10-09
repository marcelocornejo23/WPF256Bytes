IF EXISTS(SELECT 1 from sys.views where name='vInvTypesEnt' and type='v')
	DROP VIEW [pur].[vInvTypesEnt]
GO

Create View [pur].[vInvTypesEnt]
As
	Select b.InvTypeID,a.EntityID
		From [pur].[FacTypesEnt] a
		Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.EntityID
GO