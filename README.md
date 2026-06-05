# TransferenciaArchivos
Servicio Windows de Transferencia de Archivos (SFTP)
# Servicio Windows de Transferencia de Archivos (SFTP)

Proyecto final desarrollado para el curso de **Sistemas Operativos**. Este proyecto consiste en un Servicio de Windows en segundo plano (Worker Service) construido con .NET 10. Su propósito es automatizar la transferencia de archivos de forma bidireccional entre un entorno Windows local y un servidor Linux remoto utilizando protocolos seguros (SSH/SFTP).

## Equipo de Desarrollo (Estudiantes de Informática - UVG)
* Integrante 1 - Karen Andrea Reyes Lém
* Integrante 2 - Evelin Raquel Reyes Lém
* Integrante 3 - Iris Clarita González González
* Integrante 4 - Obed Isaac Tuíz Xoquic
  
## Características Principales
* **Multithreading:** Utiliza hilos independientes (`Task.Run`) para ejecutar tareas de subida (Upload) y bajada (Download) de forma concurrente sin bloquear el proceso principal.
* **Carga Dinámica:** Lee las configuraciones desde el archivo `appsettings.json` en cada ciclo, permitiendo modificar el comportamiento del servicio en caliente sin necesidad de reiniciarlo.
* **Conexión Segura:** Implementa la librería `Renci.SshNet` para cifrar la transferencia de datos a través del puerto 22.

## Requisitos Previos
1. **Windows:** SDK de .NET 10 instalado.
2. **Linux:** Un servidor Linux (o entorno WSL como Ubuntu) con el servicio `openssh-server` activo y configurado.

## Configuración

Antes de ejecutar el proyecto, debes configurar las credenciales y rutas en el archivo `appsettings.json`:

```json
"TransferSettings": {
  "SshHost": "172.29.1.51", 
  "SshPort": 22,
  "SshUser": "tu_usuario",
  "SshPassword": "tu_contraseña",
  "LocalPath": "C:\\Ruta\\Local\\Windows",
  "RemotePath": "/home/usuario/ruta_remota",
  "IntervalSeconds": 10,
  "EnableUpload": true,
  "EnableDownload": false
}
