Create Or Alter Function [pro].[ufnSetExpDateToVtoDate]
( @ExpDate char(4))
Returns Date
As
Begin
	Declare @RetVal Date
	Set @RetVal=Convert(date,dateadd(dd,-1,case when convert(int,substring(@ExpDate,3,2))>11 then
		Right('00'+Convert(varchar(2),convert(int,substring(@ExpDate,1,2))+1),2)+'0101'
		else substring(@ExpDate,1,2)+Right('00'+Convert(varchar(2),convert(int,substring(@ExpDate,3,2))+1),2)+'01'end))
	Return @RetVal
End
GO
