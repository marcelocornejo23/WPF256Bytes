Create Or Alter Function [sal].[ufnChkTendersDetailItem]
	(@DocID int,@Item int,@ProductID int)
Returns int
AS
Begin
	Declare @RetVal int
	Set @RetVal=(Select Top 1 Item From [sal].[TendersDetail]
		Where DocID=@DocID and Item=@Item 
			and ProductID<>@ProductID and ItemAlt='')
	If @RetVal is null Set @RetVal=-99999
	Return (@RetVal)
End
GO
Alter Table [sal].[TendersDetail]
	With NoCheck Add Constraint [CK_sal.TendersDetail_Item]
	Check ([ItemAlt]='A' Or [ItemAlt]='C' Or 
		[Item]<>[sal].[ufnChkTendersDetailItem]([DocID],[Item],[ProductID]))
GO
Alter Table [sal].[TendersDetail] Check Constraint [CK_sal.TendersDetail_Item]
GO
