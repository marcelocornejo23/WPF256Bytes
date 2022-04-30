Create Or Alter View [snt].[vTransacInfApp]
As
	Select ProductID=b.ProductID,BatchID=b.BatchID,b.UnitItem,a.*
		From [snt].[TransacInf] a
		Left Outer Join [pro].[ProdSerials] b On a.SerialID=b.SerialID
		Where a.State='' and a.ErrMsg=''
GO

Create Or Alter View [snt].[vTransacInfErr]
As
	Select ProductID=b.ProductID,BatchID=b.BatchID,b.UnitItem,a.*
		From [snt].[TransacInf] a
		Left Outer Join [pro].[ProdSerials] b On a.SerialID=b.SerialID
		Where a.State='' and a.ErrMsg<>''
GO

