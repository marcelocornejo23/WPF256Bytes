IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetParameters]
GO

Create Procedure [dbo].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath
		From [dbo].[Parameters] a
		Where a.ParameterID=1
End	
GO
