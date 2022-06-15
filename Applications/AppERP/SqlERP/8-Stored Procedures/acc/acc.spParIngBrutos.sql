IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegsParIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegsParIngBrutos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRegsParIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRegsParIngBrutos]
GO

Create Procedure [acc].[uspGetRegsParIngBrutos] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProvinceID,ProvinceName=a.name,
			AccVtaID=isnull(b.AccVtaID,''),
			AccVtaName=isnull(c.Name,''),
			TaxPerID=isnull(b.TaxPerID,0),
			TaxPerName=isnull(d.Name,''),
			TaxRetID=isnull(b.TaxRetID,0),
			TaxRetName=isnull(e.Name,''),
			AgentPer=isnull(b.AgentPer,0),
			AgentRet=isnull(b.AgentRet,0),
			ExentPer=isnull(b.ExentPer,0),
			ExentRet=isnull(b.ExentRet,0),
			Tasa1Per=isnull(b.Tasa1Per,0),
			IMin1Per=isnull(b.IMin1Per,0),
			Tasa2Per=isnull(b.Tasa2Per,0),
			IMin2Per=isnull(b.IMin2Per,0),
			Tasa1Ret=isnull(b.Tasa1Ret,0),
			IMin1Ret=isnull(b.IMin1Ret,0),
			Tasa2Ret=isnull(b.Tasa2Ret,0),
			IMin2Ret=isnull(b.IMin2Ret,0),
			Adelanto=isnull(b.Adelanto,0),
			TasaAdel=isnull(b.TasaAdel,0),
			CoefAdel=isnull(b.CoefAdel,0),
			FrePerAct=isnull(b.FrePerAct,'M'),
			FrePerPas=isnull(b.FrePerPas,'M'),
			FreRetAct=isnull(b.FreRetAct,'M'),
			FreRetPas=isnull(b.FreRetPas,'M'),
			AppPerAct=isnull(b.AppPerAct,''),
			AppPerPas=isnull(b.AppPerPas,''),
			AppRetAct=isnull(b.AppRetAct,''),
			AppRetPas=isnull(b.AppRetPas,''),
			CodRegPer=isnull(b.CodRegPer,0),
			CodRegRet=isnull(b.CodRegRet,0),
			CodOpePer=isnull(b.CodOpePer,0),
			CodOpeRet=isnull(b.CodOpeRet,0)
			From [gen].[Provinces] a
			Left Outer Join [acc].[ParIngBrutos] b On a.ProvinceID=b.ProvinceID
			Left Outer Join [acc].[Accounts] c On b.AccVtaID=c.AccountID
			Left Outer Join [acc].[Taxes] d On b.TaxPerID=d.TaxID
			Left Outer Join [acc].[Taxes] e On b.TaxRetID=e.TaxID
		Set @Flag=@@Rowcount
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

Create Procedure [acc].[uspUpdRegsParIngBrutos]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[ParIngBrutos]
				Set AccVtaID=x.AccVtaID,Adelanto=x.Adelanto,
					TaxPerID=x.TaxPerID,TaxRetID=x.TaxRetID,
					AgentPer=x.AgentPer,AgentRet=x.AgentRet,
					ExentPer=x.ExentPer,ExentRet=x.ExentRet,
				    Tasa1Per=x.Tasa1Per,IMin1Per=x.IMin1Per,
				    Tasa2Per=x.Tasa2Per,IMin2Per=x.IMin2Per,
				    Tasa1Ret=x.Tasa1Ret,IMin1Ret=x.IMin1Ret,
				    Tasa2Ret=x.Tasa2Ret,IMin2Ret=x.IMin2Ret,
					TasaAdel=x.TasaAdel,CoefAdel=x.CoefAdel,
					FrePerAct=x.FrePerAct,FrePerPas=x.FrePerPas,
					FreRetAct=x.FreRetAct,FreRetPas=x.FreRetPas,
					AppPerAct=x.AppPerAct,AppPerPas=x.AppPerPas,
					AppRetAct=x.AppRetAct,AppRetPas=x.AppRetPas,
					CodRegPer=x.CodRegPer,CodRegRet=x.CodRegRet,
					CodOpePer=x.CodOpePer,CodOpeRet=x.CodOpeRet,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[ParIngBrutos] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID char(2),AccVtaID char(7),
						TaxPerID int,TaxRetID int,
						AgentPer bit,AgentRet bit,
						ExentPer bit,ExentRet bit,
						Tasa1Per money,IMin1Per money,
						Tasa2Per money,IMin2Per money,
						Tasa1Ret money,IMin1Ret money,
						Tasa2Ret money,IMin2Ret money,
						FrePerAct char(1),FrePerPas char(1),
						FreRetAct char(1),FreRetPas char(1),
						AppPerAct varchar(20),AppPerPas varchar(20),
						AppRetAct varchar(20),AppRetPas varchar(20),
						Adelanto bit,TasaAdel money,CoefAdel money,
						CodRegPer int,CodRegRet int,
						CodOpePer int,CodOpeRet int) x
				Where a.ProvinceID=x.ProvinceID	
			Insert Into [acc].[ParIngBrutos]
				(ProvinceID,AccVtaID,TaxPerID,TaxRetID,
					AgentPer,AgentRet,ExentPer,ExentRet,
					Tasa1Per,IMin1Per,Tasa2Per,IMin2Per,
					Tasa1Ret,IMin1Ret,Tasa2Ret,IMin2Ret,
					Adelanto,TasaAdel,CoefAdel,
					FrePerAct,FrePerPas,FreRetAct,FreRetPas,
					AppPerAct,AppPerPas,AppRetAct,AppRetPas,
					CodRegPer,CodRegRet,CodOpePer,CodOpeRet)
				Select x.ProvinceID,x.AccVtaID,x.TaxPerID,x.TaxRetID,
					x.AgentPer,x.AgentRet,x.ExentPer,x.ExentRet,
					X.Tasa1Per,x.IMin1Per,x.Tasa2Per,x.IMin2Per,
					x.Tasa1Ret,x.IMin1Ret,x.Tasa2Ret,x.IMin2Ret,
					x.Adelanto,x.TasaAdel,x.CoefAdel,
					x.FrePerAct,x.FrePerPas,x.FreRetAct,x.FreRetPas,
					x.AppPerAct,x.AppPerPas,x.AppRetAct,x.AppRetPas,
					x.CodRegPer,x.CodRegRet,x.CodOpePer,x.CodOpeRet
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProvinceID int,AccVtaID char(7),
						TaxPerID int,TaxRetID int,
						AgentPer bit,AgentRet bit,
						ExentPer bit,ExentRet bit,
						Tasa1Per money,IMin1Per money,
						Tasa2Per money,IMin2Per money,
						Tasa1Ret money,IMin1Ret money,
						Tasa2Ret money,IMin2Ret money,
						Adelanto bit,TasaAdel money,CoefAdel money,
						FrePerAct char(1),FrePerPas char(1),
						FreRetAct char(1),FreRetPas char(1),
						AppPerAct varchar(20),AppPerPas varchar(20),
						AppRetAct varchar(20),AppRetPas varchar(20),
						CodRegPer int,CodRegRet int,
						CodOpePer int,CodOpeRet int) x
					Left Outer Join [acc].[ParIngBrutos] y On x.ProvinceID=y.ProvinceID
					Where y.ProvinceID Is Null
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
