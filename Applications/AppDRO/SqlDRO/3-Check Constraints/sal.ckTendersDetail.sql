IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[sal].[CK_sal.Tenders]') 
	AND parent_object_id = OBJECT_ID(N'[sal].[Tenders]'))
	ALTER TABLE [sal].[Tenders] DROP CONSTRAINT [CK_sal.Tenders]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnChkTenders]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnChkTenders]
GO

Create Or Alter Function [sal].[ufnChkTenders]
	(@CustomerID int,@TenderTypeID int,@TenderNum varchar(20),@TenDate date)
Returns varchar(39)
AS
Begin
	Declare @RetVal varchar(39)
	Set @RetVal=(Select Top 1 
		Right('00000000'+Convert(varchar(8),CustomerID),8)+
		Right('000'+Convert(varchar(3),TenderTypeID),3)+TenderNum+
		convert(nvarchar(max),TenDate,12)
		From [sal].[Tenders]
		Where CustomerID=@CustomerID and TenderTypeID=@TenderTypeID
			and TenderNum=@TenderNum and year(TenDate)=year(@TenDate))
	If @RetVal is null 
		Set @RetVal='XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [sal].[Tenders]
	With NoCheck Add Constraint [CK_sal.Tenders]
	Check (Right('00000000'+Convert(varchar(8),CustomerID),8)+
		Right('000'+Convert(varchar(3),TenderTypeID),3)+TenderNum+
		convert(nvarchar(max),TenDate,12)<>
		[sal].[ufnChkTenders]([CustomerID],[TenderTypeID],[TenderNum],[TenDate]))
GO
Alter Table [sal].[Tenders] Check Constraint [CK_sal.Tenders]
GO

IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[sal].[CK_sal.TendersDetail_Item]') 
	AND parent_object_id = OBJECT_ID(N'[sal].[TendersDetail]'))
	ALTER TABLE [sal].[TendersDetail] DROP CONSTRAINT [CK_sal.TendersDetail_Item]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnChkTendersDetailItem]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnChkTendersDetailItem]
GO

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
