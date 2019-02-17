IF EXISTS(SELECT 1 from sys.views where name='vEntries' and type='v')
	DROP VIEW [acc].[vEntries]
GO

Create View [acc].[vEntries]
As
	Select a.EntryID,a.EntDesc,a.EntDate,a.DocID,a.Closed,
		a.SubDiaID,SubDiaName=isnull(b.Name,''),a.StdID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [acc].[Entries] a
		Left Outer Join [acc].[SubDialy] b On a.SubDiaID=b.SubDiaID
GO
