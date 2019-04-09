CREATE TABLE [afi].[Tickets](
	[Service] [varchar](100) NOT NULL,
	[GenDate] [datetime] NULL,
	[ExpDate] [datetime] NULL,
	[Sign] [nvarchar](max) NULL,
	[Token] [nvarchar](max) NULL,
	[UpdUser] [dbo].[CreUser] NOT NULL,
	[UpdDate] [dbo].[CreDate] NOT NULL,
	[Testing] [bit] NOT NULL,
 CONSTRAINT [PK_afi.Tickets] PRIMARY KEY CLUSTERED 
(
	[Service] ASC,
	[Testing] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [afi].[Tickets] ADD  DEFAULT ((0)) FOR [Testing]
GO

ALTER Procedure [afi].[uspGetTickets] 
	(
		@Service varchar(200), @Testing bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select x.Service,x.GenDate,x.ExpDate,x.Sign,x.Token,x.Testing
			From [afi].[Tickets] x
			Where x.Service=@Service and x.Testing=@Testing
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

ALTER Procedure [afi].[uspUpdTickets]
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
				Set GenDate=x.GenDate,ExpDate=x.ExpDate,
					[Sign]=x.Sign,Token=x.Token,
					UpdUser=@UserLog,UpdDate=GetDate()
				From [afi].[Tickets] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (Service varchar(100), GenDate datetime, ExpDate datetime,
						[Sign] nvarchar(max), Token nvarchar(max), Testing bit) x
				Where a.Service=x.Service and a.Testing=x.Testing
			Insert Into [afi].[Tickets]	
				([Service],GenDate,ExpDate,[Sign],Token,Testing)
				Select x.Service,x.GenDate,x.ExpDate,x.Sign,x.Token,x.Testing
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Service varchar(100), GenDate datetime, ExpDate datetime,
						[Sign] nvarchar(max), Token nvarchar(max), Testing bit) x
					Left Outer Join [afi].[Tickets] y On x.Service=y.Service
						and y.Testing=x.Testing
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
