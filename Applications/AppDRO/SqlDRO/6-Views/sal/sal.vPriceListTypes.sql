Create Or Alter View [sal].[vPriceListTypes]
As
	Select a.*,GroupName=b.Name
		From [sal].[PriceListTypes] a
		Left Outer Join [pro].[ProductGroups] b On a.GroupID=b.GroupID
GO

