IF EXISTS(SELECT 1 from sys.views where name='vInvTypeEnt' and type='v')
	DROP VIEW [sal].[vInvTypeEnt]
GO

Create View [sal].[vInvTypeEnt]
As
	Select b.InvTypeID,a.EntityID
		From [sal].[FacTypesEnt] a
		Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.EntityID
GO