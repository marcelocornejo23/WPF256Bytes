IF EXISTS(SELECT 1 from sys.views where name='vAdmDocTypes' and type='v')
	DROP VIEW [sal].[vAdmDocTypes]
GO

Create View [sal].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.CustTypeID,CustTypeName=c.Name,a.IsRequired
		From [sal].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [sal].[CustomerTypes] c On a.CustTypeID=c.CustTypeID
GO