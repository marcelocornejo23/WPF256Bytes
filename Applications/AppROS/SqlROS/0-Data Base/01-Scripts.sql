DECLARE @MAX INT
SELECT @MAX=ISNULL(MAX(FieldID),0) From [aut].[ArchivosCampos]
DBCC CHECKIDENT ('[aut].[ArchivosCampos]', RESEED,@MAX)
GO
