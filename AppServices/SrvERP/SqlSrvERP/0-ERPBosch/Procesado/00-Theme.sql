Set Identity_Insert [256DRO].[dbo].[Themes] On
Insert Into [256DRO].[dbo].[Themes]
	(ThemeID,Name,Skin,Active,Enabled,CreUser,CreDate)
	Select a.ThemeID,a.Name,a.Skin,a.Active,a.Enabled,a.CreUser,a.CreDate
		From [256ERP].[dbo].[Themes] a
		Left Outer Join [256DRO].[dbo].[Themes] b On a.ThemeID=b.ThemeID
		Where b.ThemeID is null
Set Identity_Insert [256DRO].[dbo].[Themes] Off
GO
