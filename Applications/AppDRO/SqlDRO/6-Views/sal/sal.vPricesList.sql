Create Or Alter View [sal].[vPricesList]
As
	Select a.PListID,a.Name,a.PListTypeID,PListTypeName=isnull(b.Name,''),
		a.BasListID,a.DaysDue,a.PerUtiMin,a.PerUtiSug,a.PerUtiAdj,a.LOferID,
		a.PerHosMin,a.PerHosSug,a.PerHosAdj,a.Codigo,
		a.Active,a.Enabled,a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [sal].[PricesList] a
		Left Outer Join [sal].[PriceListTypes] b On a.PListTypeID=b.PListTypeID
GO
