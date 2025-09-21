Use Master
GO

--1. Crear la auditoría (archivo destino de logs)
--Esto define dónde se guardarán los archivos .sqlaudit.
CREATE SERVER AUDIT Auditoria_Logins
TO FILE (
    FILEPATH = 'C:\SQL\AuditLogs\',  -- 📁 Cambia esta ruta si es necesario
    MAXSIZE = 10 MB, 
    MAX_ROLLOVER_FILES = 10,
    RESERVE_DISK_SPACE = OFF
)
WITH (ON_FAILURE = CONTINUE);
GO

--2. Crear la especificación de auditoría (qué eventos quieres auditar)
--En este caso: logins exitosos (SUCCESSFUL_LOGIN_GROUP) y logouts (LOGOUT_GROUP):
CREATE SERVER AUDIT SPECIFICATION Especificacion_Logins
FOR SERVER AUDIT Auditoria_Logins
ADD (SUCCESSFUL_LOGIN_GROUP),
ADD (LOGOUT_GROUP);
GO

--3. Habilitar la auditoría y su especificación
ALTER SERVER AUDIT Auditoria_Logins WITH (STATE = ON);
ALTER SERVER AUDIT SPECIFICATION Especificacion_Logins WITH (STATE = ON);
GO

--4 Ver los eventos auditados
SELECT
    event_time,
    action_id,
    succeeded,
    server_principal_name AS Usuario,
    client_ip,
    session_id,
    server_instance_name,
    statement
FROM sys.fn_get_audit_file('C:\SQL\AuditLogs\*.sqlaudit', NULL, NULL)
ORDER BY event_time DESC;
GO

--5-DESACTIVAR LA AUDITORIA
ALTER SERVER AUDIT SPECIFICATION Especificacion_Logins WITH (STATE = OFF);
ALTER SERVER AUDIT Auditoria_Logins WITH (STATE = OFF);
GO
