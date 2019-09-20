IF EXISTS(SELECT 1 from sys.views where name='vFacTypes' and type='v')
	DROP VIEW [pur].[vFacTypes]
GO

Create View [pur].[vFacTypes]
As
	Select a.FacTypeID,a.name,a.active,a.enabled,a.InvTypeID,
		a.AccAcrID,AccAcrName=isnull(b.name,''),a.GciaTypeID,
		a.DecPrice,a.UniPrice,a.DruPrice,
		a.EnabledPBase,a.EnabledDisc1,a.EnabledDisc2,a.EnabledPrice,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[FacTypes] a
		Left Outer Join [acc].[Accounts] b On a.AccAcrID=b.AccountID
GO
