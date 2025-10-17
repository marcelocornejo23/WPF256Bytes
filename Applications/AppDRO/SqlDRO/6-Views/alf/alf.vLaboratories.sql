Create Or Alter View [alf].[vLaboratories]
As
	Select a.LaboratoryID,a.Name,a.Active,a.Enabled,
		a.DaysUpdCostTroq,a.DaysUpdCostHosp,a.Disc1,a.Disc2,a.Disc3,
		a.SupplierID,SupplierName=isnull(b.Name,''),a.SuppInvID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [alf].[Laboratories] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
GO
