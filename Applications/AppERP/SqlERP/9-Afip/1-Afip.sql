Create Schema afi
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Tickets' AND TABLE_SCHEMA = 'afi')
    DROP TABLE  [afi].[Tickets]
GO

CREATE TABLE [afi].[Tickets](
	[Service] [varchar](100) NOT NULL,
	[GenDate] [datetime],
	[DueDate] [datetime],
	[Sign] [nvarchar](max),
	[Token] [nvarchar](max),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_afi.Tickets] PRIMARY KEY CLUSTERED 
([Service] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[afi].[uspGetTickets]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [afi].[uspGetTickets]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[afi].[uspUpdTickets]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [afi].[uspUpdTickets]
GO

Create Procedure [afi].[uspGetTickets] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select x.Service,x.GenDate,x.DueDate,x.Sign,x.Token
			From [afi].[Tickets] x
			Where x.Service=@Condition
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [afi].[uspUpdTickets]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [afi].[Tickets]
				Set GenDate=x.GenDate,DueDate=x.DueDate,
					[Sign]=x.Sign,Token=x.Token,
					UpdUser=@UserLog,UpdDate=GetDate()
				From [afi].[Tickets] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (Service varchar(100), GenDate datetime, DueDate datetime,
						[Sign] nvarchar(max), Token nvarchar(max)) x
				Where a.Service=x.Service	
			Insert Into [afi].[Tickets]	
				([Service],GenDate,DueDate,[Sign],Token)
				Select x.Service,x.GenDate,x.DueDate,x.Sign,x.Token
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Service varchar(100), GenDate datetime, DueDate datetime,
						[Sign] nvarchar(max), Token nvarchar(max)) x
					Left Outer Join [afi].[Tickets] y On x.Service=y.Service
					Where y.Service Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FCETesting' AND TABLE_SCHEMA = 'afi')
    DROP TABLE  [afi].[FCETesting]
GO

CREATE TABLE [afi].[FCETesting](
	[PtoVta] [int] NOT NULL,
	[FCNro] [int] NOT NULL,
	[NDNro] [int] NOT NULL,
	[NCNro] [int] NOT NULL,
	[CAE] [char](14) NOT NULL,
	[CAEVto] [char](8) NOT NULL
) ON [PRIMARY]
GO

Insert Into [afi].[FCETesting]
	(PtoVta,FCNro,NDNro,NCNro,CAE,CAEVto) Values (999,20000,1000,5000,'12345678901234','20211231')
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[afi].[uspGetFCETesting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [afi].[uspGetFCETesting]
GO
Create Procedure [afi].[uspGetFCETesting] 
(
	@Doc varchar(2),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @CbteNro int=(Select Top 1 case 
			when @Doc='FC' then FCNro
			when @Doc='ND' then NDNro
			when @Doc='NC' then NCNro end 
			From [afi].[FCETesting]) 
		Update [afi].[FCETesting] Set 
			FCNro=case when @Doc='FC' then FCNro+1 else FCNro end,
			NDNro=case when @Doc='ND' then NDNro+1 else NDNro end,
			NCNro=case when @Doc='NC' then NCNro+1 else NCNro end
		Select PtoVta,CbteNro=@CbteNro,CAE,CAEVto
			From [afi].[FCETesting]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
