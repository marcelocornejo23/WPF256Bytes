IF EXISTS(SELECT 1 from sys.views where name='vInvTypesEnt' and type='v')
	DROP VIEW [sal].[vInvTypesEnt]
GO

Create View [sal].[vInvTypesEnt]
As
	Select b.InvTypeID,a.EntityID
		From [sal].[FacTypesEnt] a
		Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.EntityID
GO