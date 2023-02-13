Create or Alter View [med].[vPrescriptions]
As
Select a.*,MedInsName=isnull(b.Name,''),RNOS=isnull(b.RNOS,''),
	MemberName=isnull(c.Name,''),MembCode=isnull(c.MembCode,'')
	From [med].[Prescriptions] a
	Left Outer Join [med].[Insurances] b On a.MedInsID=b.MedInsID
	Left Outer Join [med].[Members] c On a.MemberID=c.MemberID
GO

