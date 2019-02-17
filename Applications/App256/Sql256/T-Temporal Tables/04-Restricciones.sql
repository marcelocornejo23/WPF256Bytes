-- NO SE PERMITE CASCADE EN TABLAS VERSIONADAS
Alter Table [tmp].[DocsDetail] With Check
	Add Constraint [FK_tmp.DocsDetail_Docs] Foreign Key ([DocID])
	References [tmp].[Docs] ([DocID])
	On Delete Cascade
GO

-- NO SE PERMITEN TRIGGER INSTEAD OF EN TABLAS VERSIONADAS
Create Trigger [tmp].[idDocs] On [tmp].[Docs] Instead Of Delete As
Begin
	Delete From tmp.DocsDetails Where DocID In
		(Select DocID From deleted)
	Delete From tmp.Docs Where DocID In
		(Select DocID From deleted)
End
GO

-- SI SE BORRA EL PADRE FALLA SI TIENE HIJOS
Alter Table [tmp].[DocsDetail] With Check
	Add Constraint [FK_tmp.DocsDetail_Docs] Foreign Key ([DocID])
	References [tmp].[Docs] ([DocID])
GO
Alter Table [tmp].[DocsDetail] Check Constraint [FK_tmp.DocsDetail_Docs]
GO

-- SI SE PERMITEN TRIGGER AFTER EN TABLAS VERSIONADAS
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[tmp].[fdDocs]'))
	Drop Trigger [tmp].[fdDocs]
GO
Create Trigger [tmp].[fdDocs] On [tmp].[Docs] For Delete As
Begin
	Delete From tmp.DocsDetail Where DocID In
		(Select DocID From deleted)
End
GO

Delete From tmp.Docs Where DocID=1

-- PERO SI SE UTILIZA FALLARA EL TRIGGER FOR DELETE
Alter Table [tmp].[DocsDetail] 
DROP CONSTRAINT [FK_tmp.DocsDetail_Docs]
GO

Select * from tmp.Docs
Select * from tmp.DocsDetail

Delete From tmp.Docs Where DocID=1