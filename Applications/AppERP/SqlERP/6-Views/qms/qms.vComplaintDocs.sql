IF EXISTS(SELECT 1 from sys.views where name='vComplaintDocs' and type='v')
	DROP VIEW [qms].[vComplaintDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vComplaintDocs]
As
Select DocTyp,DocID,ComplaintID,Complaint From
(
	Select a.DocTyp,a.DocID,a.ComplaintID,Complaint=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.ComplaintID Desc) y
		From [qms].[ComplaintDocs] a
		Left Outer Join [qms].[Complaints] b On a.ComplaintID=b.DocID
) z
Where y=1
GO