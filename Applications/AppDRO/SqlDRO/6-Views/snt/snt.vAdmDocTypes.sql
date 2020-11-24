Create Or Alter View [snt].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.ATypeID,ATypeName=c.Name,a.IsRequired
		From [snt].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
GO
