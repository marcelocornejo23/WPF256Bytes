Create Or Alter View [sal].[vPricesList]
As
	Select a.PListID,a.Name,a.PListTypeID,PListTypeName=isnull(b.Name,''),
		a.BasListID,a.DaysDue,a.LOferID,a.Codigo,
		a.PerUtiMis,a.PerUtiMin,a.PerUtiSug,a.PerUtiAdj,DesctoTro,
		a.PerHosMis,a.PerHosMin,a.PerHosSug,a.PerHosAdj,DesctoHos,
		a.Active,a.Enabled,a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [sal].[PricesList] a
		Left Outer Join [sal].[PriceListTypes] b On a.PListTypeID=b.PListTypeID
GO
