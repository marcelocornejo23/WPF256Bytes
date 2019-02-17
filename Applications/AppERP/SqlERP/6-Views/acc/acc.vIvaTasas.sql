IF EXISTS(SELECT 1 from sys.views where name='vIvaTasas' and type='v')
	DROP VIEW [acc].[vIvaTasas]
GO

Create View [acc].[vIvaTasas]
As
Select a.IvaTasaID,a.Name,a.Tasa,a.ActiveSal,a.ActivePur,a.IvaBookGral,
	a.IvaTypeID,IvaTypeName=b.Name,
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
	From [acc].[IvaTasas] a
	Left Outer Join [acc].[IvaTasaTypes] b On a.IvaTypeID=b.IvaTypeID
GO