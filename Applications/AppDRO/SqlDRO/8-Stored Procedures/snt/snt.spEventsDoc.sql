IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetEventsDoc]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetEventsDoc]
GO

Create Or Alter Procedure [snt].[uspGetEventsDoc]
(
	@EventTypeID int,@ATypeSID int,@ATypeTID int
)
As
Begin
	Select *
		From [snt].[vEvents]
		Where EventTypeID=@EventTypeID 
			and (ATypeSID=@ATypeSID Or @ATypeSID=0)
			and (ATypeTID=@ATypeTID Or @ATypeTID=0)
End	
GO