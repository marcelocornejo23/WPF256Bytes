IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIvaTasaTypes]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIvaTasaTypes]
GO

Create Procedure [acc].[uspGetIvaTasaTypes]
As
Begin
	Select IvaTypeID,Name
		From [acc].[IvaTasaTypes]
End	
GO