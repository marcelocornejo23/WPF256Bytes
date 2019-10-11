	Select EntityID,FacTypeID,Description
	From (
	Select a.EntityID,a.FacTypeID,a.Description,
		row_number() over (partition by a.EntityID Order By a.IsDefault Desc,a.Active Desc,a.OrdNum) RowNum
		From [sal].[FacTypesEnt] a
		Group By a.EntityID,a.FacTypeID,a.Description,a.IsDefault,a.Active,a.OrdNum) x
	Where x.RowNum=1
