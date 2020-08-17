-- para poder utilizarlo
sp_configure -- ver configuracion
Exec sp_configure 'external scripts enabled', 1
ReConfigure With Override
GO

-- ejemplo de ejecucion de un script python
exec sp_execute_external_script
@language=N'Python',
@script = N'
import sys
print(sys.version)
'
GO

-- probar envio de parametros
exec sp_execute_external_script
@language=N'Python',
@script = N'OutputDataSet = InputDataSet
print("Input data is {0}".format(InputDataSet))
',
@input_data_1 =N'Select 1 as col'
GO