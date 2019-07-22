IF EXISTS(SELECT 1 from sys.views where name='vFacTypes' and type='v')
	DROP VIEW [sal].[vFacTypes]
GO

Create View [sal].[vFacTypes]
As
	Select a.FacTypeID,a.name,a.active,a.enabled,a.InvTypeID,
		a.AccAcrID,AccAcrName=isnull(b.name,''),
		a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[FacTypes] a
		Left Outer Join [acc].[Accounts] b On a.AccAcrID=b.AccountID
GO
