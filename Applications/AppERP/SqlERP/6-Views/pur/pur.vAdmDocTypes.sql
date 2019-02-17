IF EXISTS(SELECT 1 from sys.views where name='vAdmDocTypes' and type='v')
	DROP VIEW [pur].[vAdmDocTypes]
GO

Create View [pur].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.SuppTypeID,SuppTypeName=c.Name,a.IsRequired
		From [pur].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [pur].[SupplierTypes] c On a.SuppTypeID=c.SuppTypeID
GO