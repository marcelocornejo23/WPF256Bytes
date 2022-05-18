Create Or Alter Procedure [snt].[uspRepTransacPenDet]
(
	@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacPenDet]
			Where DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
				and (@Doc='' Or Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacErrSum]
(
	@ErrState char(1),@Doc char(2),@ErrorID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select ErrState=case when State='G' then 'GESTIONADO' 
			when State='F' then 'FINALIZADO' else 'PENDIENTE' end,
			ErrorID,Description,Doc,Series=sum(Series)
			From [snt].[vTransacErrSum]
			Where DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
				and (@ErrState='' Or State=@ErrState)
				and (@Doc='' Or Doc=@Doc)
				and (@ErrorID=0 Or ErrorID=@ErrorID)
			Group By State,ErrorID,Description,Doc
	End Try
	Begin Catch
		Declare @ErrID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacErrDet]
(
	@ErrState char(1),@Doc char(2),@ErrorID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select ErrState=case when State='G' then 'GESTIONADO' 
			when State='F' then 'FINALIZADO' else 'PENDIENTE' end,*
			From [snt].[vTransacInfDet]
			Where State In ('','F','G') and ErrMsg<>''
				and DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
				and (@ErrState='' Or State=@ErrState)
				and (@Doc='' Or Doc=@Doc)
				and (@ErrorID=0 or [snt].[ufnGetErrorID](ErrMsg)=@ErrorID)
	End Try
	Begin Catch
		Declare @ErrID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacInfDet]
(
	@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDet]
			Where State=' '
				and DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
				and (@Doc='' Or Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacInfSer]
(
	@SerialID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDet]
			Where State=' '
				and SerialID=@SerialID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacInfFul]
(
	@SerialID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDet]
			Where SerialID=@SerialID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacInfDoc]
(
	@Doc char(2),@DocPto int,@DocNum int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDet]
			Where State=' '
				and Doc=@Doc and DocPto=@DocPto and DocNum=@DocNum
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacInfTra]
(
	@TransNum bigint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDet]
			Where TransNum=@TransNum
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepTransacAnnDet]
(
	@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacAnnDet]
			Where DocDate>=@DateIni and DocDate<DATEADD(dd,1,@DateEnd)
				and (@Doc='' Or Doc=@Doc)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter View [snt].[vTransacInfStt]
As
	Select a.UpdDate,a.SerialID,
		Doc=case when a.Doc='CI' then a.DocTyp else a.Doc end,
		DocID=case when a.Doc='CI' then a.DocTypID else a.DocID end
		From [sto].[Transactions] a
		Where a.SerialID>0
GO

Create Or Alter Function [snt].[ufnRepTransacInfStt]
	(
		@Doc char(2),@DateIni char(8),@DateEnd char(8)
	)
Returns Table
As
Return
(	
	Select a.CreDate,DocDate=b.UpdDate,a.Doc,a.SerialID,
		EntityID=case when a.ErrMsg='' then 1 else 2 end,
		EntityName=case when a.ErrMsg='' then 'APROBADAS' else 'RECHAZADAS' end
		From [snt].[TransacInf]  a
		Left Outer Join [snt].[vTransacInfStt] b On a.SerialID=b.SerialID
			and a.Doc=b.Doc and a.DocID=b.DocID
		Where a.State=' ' 
			and b.UpdDate>=@DateIni and b.UpdDate<dateadd(dd,1,@DateEnd)
			and (@Doc='' Or a.Doc=@Doc)
)
GO

Create Or Alter Procedure [snt].[uspRepTransacInfStt]
(
	@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Periodo,OrdNum,Concepto,
			ENE=case when [01] is null then 0 else [01] end,
			FEB=case when [02] is null then 0 else [02] end,
			MAR=case when [03] is null then 0 else [03] end,
			ABR=case when [04] is null then 0 else [04] end,
			MAY=case when [05] is null then 0 else [05] end,
			JUN=case when [06] is null then 0 else [06] end,
			JUL=case when [07] is null then 0 else [07] end,
			AGO=case when [08] is null then 0 else [08] end,
			SEP=case when [09] is null then 0 else [09] end,
			OCT=case when [10] is null then 0 else [10] end,
			NOV=case when [11] is null then 0 else [11] end,
			DIC=case when [12] is null then 0 else [12] end
			From (
			Select Periodo=DATEPART(YEAR,DocDate),MesNum=DATEPART(MONTH,DocDate),
				OrdNum=EntityID,Concepto=EntityName,
				Total=Count(SerialID)
				From [snt].[ufnRepTransacInfStt](@Doc,@DateIni,@DateEnd)
				Group By EntityID,EntityName,
					DATEPART(YEAR,DocDate),DATEPART(MONTH,DocDate)
					) v PIVOT (Sum(Total) For MesNum
					In ([01],[02],[03],[04],[05],[06],
					[07],[08],[09],[10],[11],[12])) as PT
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

