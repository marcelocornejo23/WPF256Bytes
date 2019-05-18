IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdActualizacion]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdActualizacion]
GO

Create Procedure [dbf].[uspUpdActualizacion]
(
	@Tabla varchar(10),@IniDate datetime,
	@Registros int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Rows int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Update [dbf].[Actualizacion]
				Set Registros=@Registros,
					IniDate=@IniDate,EndDate=getdate()
				From [dbf].[Actualizacion]
				Where Tabla=@Tabla
			If @@ROWCOUNT=0
				Insert Into [dbf].[Actualizacion]
					(Tabla,Registros,IniDate,EndDate)
					Values (@Tabla,@Registros,@IniDate,getdate())
		Commit Transaction
	End Try
	Begin Catch
		Set @Rows=-1
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Rows
GO
