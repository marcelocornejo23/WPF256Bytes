IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[acc].[CK_acc.RetencionesAct_Certificado]') 
	AND parent_object_id = OBJECT_ID(N'[acc].[RetencionesAct]'))
	ALTER TABLE [acc].[RetencionesAct] DROP CONSTRAINT [CK_acc.RetencionesAct_Certificado]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnChkRetencionesAct]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [acc].[ufnChkRetencionesAct]
GO

Create Function [acc].[ufnChkRetencionesAct]
	(@DocID int,@Cuit char(11),@TaxID int,@DocPto int, @DocNum int)
Returns char(11)
AS
Begin
	Declare @RetVal char(11)
	Set @RetVal=(Select Top 1 Cuit From [acc].[RetencionesAct]
		Where DocID<>@DocID 
			and Cuit=@Cuit and TaxID=@TaxID
			and DocPto=@DocPto and DocNum=@DocNum)
	If @RetVal is null Set @RetVal='99999999999'
	Return (@RetVal)
End
GO
Alter Table [acc].[RetencionesAct]
	With NoCheck Add Constraint [CK_acc.RetencionesAct_Certificado]
	Check ((DocPto=0 and DocNum=0) Or [Cuit]<>[acc].[ufnChkRetencionesAct]([DocID],[Cuit],[TaxID],[DocPto],[DocNum]))
GO
ALTER TABLE [acc].[RetencionesAct] CHECK CONSTRAINT [CK_acc.RetencionesAct_Certificado]
GO


