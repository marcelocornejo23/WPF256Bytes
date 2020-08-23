IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[erp].[ufnGetEventTypeID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [erp].[ufnGetEventTypeID]
GO

Create Function [erp].[ufnGetEventTypeID](@EventID int)
Returns Int
As
Begin
	Declare @RetVal int=(Select b.EventTypeID
		From [256DRO].[snt].[Events] a
		Left Outer Join [256DRO].[snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
		Where a.EventID=@EventID)
	Return case when @RetVal is null then 0 else @RetVal end
End
GO
