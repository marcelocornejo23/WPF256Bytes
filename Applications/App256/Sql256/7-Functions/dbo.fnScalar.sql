Select Convert(varchar(10),GetDate(),103)
Select Convert(varchar(10),GetDate(),111)
GO

Create Function dbo.ufnSplitList
(
    @List varchar(max)
)
Returns @RtnValue Table
(
    Id INT IDENTITY(1,1),
    Value VARCHAR(max)
)
As
Begin
	Declare @SplitOn varchar(5) = ','
	Set @List = (REPLACE(@List, '''', ''))
	While (CHARINDEX(@SplitOn,@List)>0)
	Begin
		Insert Into @RtnValue (value)
		Select Value = LTRIM(RTRIM(SUBSTRING(@List, 1, CHARINDEX(@SplitOn, @List)-1)))  
		Set @List = SUBSTRING(@List, CHARINDEX(@SplitOn,@List) + LEN(@SplitOn), LEN(@List))
	End
	Insert Into @RtnValue (Value)
	Select Value = LTRIM(RTRIM(@List))
	Return
End
GO

Create Or Alter Function [dbo].[ufnGetWeekDay]
	(@Date date)
Returns Tinyint
As
Begin
	If @Date is null Set @Date=GETDATE()
	Declare @RetVal tinyint
	-- el primer dia de la semana es domingo 
	-- el primer dia de la semana es domingo 
	-- 1234567
	-- DLMMJVS
	Select @RetVal=case datepart(dw,@Date)
	  when  isnull(nullif((7- @@datefirst + 1) % 7,0),7) then 1
	  when  isnull(nullif((7- @@datefirst + 2) % 7,0),7) then 2
	  when  isnull(nullif((7- @@datefirst + 3) % 7,0),7) then 3
	  when  isnull(nullif((7- @@datefirst + 4) % 7,0),7) then 4
	  when  isnull(nullif((7- @@datefirst + 5) % 7,0),7) then 5
	  when  isnull(nullif((7- @@datefirst + 6) % 7,0),7) then 6
	  when  isnull(nullif((7- @@datefirst + 7) % 7,0),7) then 7
	  end		
	Return @RetVal
End
GO

Create or Alter Function [dbo].[ufnGetWeekMonth]
	(@Date date)
Returns int
As
Begin
	Declare @RetVal int
	Select @RetVal=(select datepart(week,@Date) 
		- datepart(week, dateadd(dd,-day(@Date)+1,@Date))+1)
	Return @RetVal
End
GO

Create Or Alter Function [dbo].[ufnGetSDayName]
	(@Date date)
Returns char(3)
As
Begin
	Declare @RetVal char(3)
	Select @RetVal=case datepart(dw,@Date)
	  when  isnull(nullif((7- @@datefirst + 1) % 7,0),7) then 'DOM'
	  when  isnull(nullif((7- @@datefirst + 2) % 7,0),7) then 'LUN'
	  when  isnull(nullif((7- @@datefirst + 3) % 7,0),7) then 'MAR'
	  when  isnull(nullif((7- @@datefirst + 4) % 7,0),7) then 'MIE'
	  when  isnull(nullif((7- @@datefirst + 5) % 7,0),7) then 'JUE'
	  when  isnull(nullif((7- @@datefirst + 6) % 7,0),7) then 'VIE'
	  when  isnull(nullif((7- @@datefirst + 7) % 7,0),7) then 'SAB'
	  end	
	Return @RetVal
End
GO

--Create Function [dbo].[ufnStrZero](@nID int,@nLen int)
--Returns Varchar(20)
--As
--Begin
--	Declare @RetVal varchar(20)
--	Set @RetVal=LTRIM(RTRIM(STR(@nID)))
--	Set @nLen=@nLen-len(@RetVal)
--	If @nLen>0
--		Set @RetVal=REPLICATE('0',@nLen)+@RetVal
--	Return @RetVal 
--End
--GO

--Create Function [dbo].[ufnDtoANSI](@Date datetime)
--Returns Char(21)
--As
--Begin
--	Declare @Day char(2),
--		@Month char(2),
--		@Year char(4),
--		@Hour char(2),
--		@Minute char(2),
--		@Second char(2),
--		@MilliSecond char(3)
--	Set @Day=rtrim(convert(char(2),datepart(day,@Date)))
--	If Len(@Day)=1 Set @Day='0'+@Day
--	Set @Month=rtrim(convert(char(2),datepart(month,@Date)))
--	If Len(@Month)=1 Set @Month='0'+@Month
--	Set @Year=convert(char(4),datepart(year,@Date))
--	Set @Hour=rtrim(convert(char(2),datepart(hour,@Date)))
--	If Len(@Hour)=1	Set @Hour='0'+@Hour
--	Set @Minute=rtrim(convert(char(2),datepart(minute,@Date)))
--	If Len(@Minute)=1 Set @Minute='0'+@Minute
--	Set @Second=rtrim(convert(char(2),datepart(second,@Date)))
--	If Len(@Second)=1 Set @Second='0'+@Second
--	Set @MilliSecond=rtrim(convert(char(3),datepart(millisecond,@Date)))
--	If Len(@MilliSecond)=1 Set @MilliSecond='00'+@MilliSecond
--	If Len(@MilliSecond)=2 Set @MilliSecond='0'+@MilliSecond
--	Return @Year+@Month+@Day+' '+@Hour+':'+@Minute+':'+@Second+'.'+@MilliSecond
--End
--GO

--Create Function [dbo].[ufnDtoDD_MM_YY](@Date datetime)
--Returns Char(8)
--AS
--Begin
--	Declare @cD char(2),@cM char(2),@cY char(2)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=substring(convert(char(4),datepart(year,@Date)),3,2)
--	Return (@cD+'/'+@cM+'/'+@cY)
--End
--GO

--Create Function [dbo].[ufnDtoDD_MM_YYYY](@Date datetime)
--Returns Char(10)
--AS
--Begin
--	Declare @cD char(2),@cM char(2),@cY char(4)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=convert(char(4),datepart(year,@Date))
--	Return (@cD+'/'+@cM+'/'+@cY)
--End
--GO

--Create Function [dbo].[ufnDtoDDMMYY](@Date datetime)
--Returns Char(8)
--AS
--Begin
--	Declare @cD char(2),@cM char(2),@cY char(2)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=substring(convert(char(4),datepart(year,@Date)),3,2)
--	Return (@cD+@cM+@cY)
--End
--GO

--Create Function [dbo].[ufnDtoDDMMYYYY](@Date datetime)
--Returns Char(8)
--AS
--Begin
--	Declare @cD char(2),@cM char(2),@cY char(4)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=convert(char(4),datepart(year,@Date))
--	Return (@cD+@cM+@cY)
--End
--GO

--Create Function [dbo].[ufnDtoYYYYMMDD](@Date datetime)
--Returns Char(8)
--AS
--Begin
--	Declare @cD char(2),@cM char(2),@cY char(4)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=convert(char(4),datepart(year,@Date))
--	Return (@cY+@cM+@cD)
--End
--GO

--Create Function [dbo].[ufnEtoDD_MM_YY](@ExpDate char(4))
--Returns Char(8)
--AS
--Begin
--	Declare @Date smalldatetime 
--	Set @Date=DATEADD(mm,1,'20'+@expdate+'01')-1
--	Declare @cD char(2),@cM char(2),@cY char(2)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=substring(convert(char(4),datepart(year,@Date)),3,2)
--	Return (@cD+'/'+@cM+'/'+@cY)
--End
--GO

--Create Function [dbo].[ufnEtoDD_MM_YYYY](@ExpDate char(4))
--Returns Char(10)
--AS
--Begin
--	Declare @Date smalldatetime 
--	Set @Date=DATEADD(mm,1,'20'+@expdate+'01')-1
--	Declare @cD char(2),@cM char(2),@cY char(4)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY='20'+substring(convert(char(4),datepart(year,@Date)),3,2)
--	Return (@cD+'/'+@cM+'/'+@cY)
--End
--GO

--Create Function [dbo].[ufnFirstDayOfMonth]
--	(@Date datetime)
--Returns Char(8)
--As
--Begin
--	Return Substring(dbo.ufnDtoYYYYMMDD(@Date),1,6)+'01'
--End
--GO

--Create Function [dbo].[ufnGetDate]
--	()
--Returns SmallDateTime
--/* devuelve la fecha de ejecucion de la ultima instruccion ejecutada que usualmente es hoy
--se utilizaria esta funcion dentro de otras funciones puesto que en una funcion no se permite 
--usar getdate()*/
--As
--Begin
--	Declare @RetVal SmallDateTime
--	Select @RetVal=convert(varchar(10),Max(Last_Batch),112) 
--		From [Master].[dbo].[SysProcesses]
--	Return @RetVal
--End
--GO

--Create Function [dbo].[ufnIsChar]
--	(
--		@String varchar(250)
--	)
--Returns Bit
--As
--Begin
--	Declare @Index tinyint
--	Declare @RetVal bit
--	Set @Index=1
--	Set @RetVal=0	-- is numeric
--	Set @String=rtrim(@String)
--	While @Index<=len(@String) and @RetVal=0
--		Begin
--			If Ascii(substring(@String,@Index,1))<48 or 
--				Ascii(substring(@String,@Index,1))>57
--				Set @RetVal=1
--			Set @Index=@Index+1
--		End
--	Return @RetVal
--End
--GO

--Create Function [dbo].[ufnIsPrimaryKeyIdentity]
--	(
--		@Table sysname
--	)
--Returns TinyInt
--As
--Begin
--	Declare @RetVal Tinyint
--	Declare @ColName sysname
--	Select @ColName=name From syscolumns
--		Where id=object_id(@Table) and colstat & 1=1
--	Set @RetVal=(Select columnproperty(object_id(@Table),@ColName,'isidentity'))
--	Return @RetVal
--End
--GO

--Create Function [dbo].[ufnLastDayOfMonth]
--	(@Date datetime)
--Returns Char(8)
--As
--Begin
--	Declare @Date1 Char(8),@Date2 SmallDateTime
--	Set @Date1=dbo.ufnDtoYYYYMMDD(@Date)
--	If Substring(@Date1,5,2)='12'
--		Set @Date1=dbo.ufnStrZero(convert(int,substring(@Date1,1,4))+1,4)+'0101'
--	Else
--		Set @Date1=substring(@Date1,1,4)+dbo.ufnStrZero(convert(int,substring(@Date1,5,2))+1,2)+'01'
--	Set @Date2=convert(smalldatetime,@Date1)-1
--	Return dbo.ufnDtoYYYYMMDD(@Date2)
--End
--GO

--Create Function [dbo].[ufnTtoDD_MM_YY](@Date datetime)
--Returns Char(19)
--AS
--Begin
--	Declare @cD char(2),@cM char(2),@cY char(2),
--		@cH char(2),@cI char(2),@cS char(2)
--	Set @cD=rtrim(convert(char(2),datepart(day,@Date)))
--	If len(@cD)=1 set @cD='0'+@cD
--	Set @cM=rtrim(convert(char(2),datepart(month,@Date)))
--	If len(@cM)=1 set @cM='0'+@cM
--	Set @cY=substring(convert(char(4),datepart(year,@Date)),3,2)
--	Set @cH=rtrim(convert(char(2),datepart(hour,@Date)))
--	If len(@cH)=1 set @cH='0'+@cH
--	Set @cI=rtrim(convert(char(2),datepart(minute,@Date)))
--	If len(@cI)=1 set @cI='0'+@cI
--	Set @cS=rtrim(convert(char(2),datepart(second,@Date)))
--	If len(@cS)=1 set @cS='0'+@cS
--	Return (@cD+'/'+@cM+'/'+@cY+' '+@cH+':'+@cI+':'+@cS)
--End
--GO


