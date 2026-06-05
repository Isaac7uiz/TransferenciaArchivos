using Microsoft.Extensions.Options;
using Renci.SshNet;
using SftpTransferService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;

    public Worker(ILogger<Worker> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Servicio Windows de Transferencia Iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            // Vuelve a leer la configuración en cada ciclo (Revisión constante)
            var settings = _configuration.GetSection("TransferSettings").Get<TransferSettings>();

            if (settings != null)
            {
                _logger.LogInformation("Comprobando tareas de transferencia activas...");
                
                // Lista de hilos/tareas concurrentes
                var transferTasks = new List<Task>();

                // Hilo para la Carga (Upload)
                if (settings.EnableUpload)
                {
                    transferTasks.Add(Task.Run(() => ExecutingUpload(settings), stoppingToken));
                }

                // Hilo para la Descarga (Download)
                if (settings.EnableDownload)
                {
                    transferTasks.Add(Task.Run(() => ExecutingDownload(settings), stoppingToken));
                }

                // Espera a que ambos hilos terminen sus tareas asignadas en esta iteración
                await Task.WhenAll(transferTasks);
            }

            // Intervalo de espera antes de la siguiente revisión (definido en el JSON)
            int delayMilliseconds = (settings?.IntervalSeconds ?? 30) * 1000;
            await Task.Delay(delayMilliseconds, stoppingToken);
        }

        _logger.LogInformation("Servicio Windows de Transferencia Detenido.");
    }

    private void ExecutingUpload(TransferSettings config)
    {
        _logger.LogInformation("[UPLOAD] Iniciando hilo de subida hacia Linux...");
        try
        {
            if (!Directory.Exists(config.LocalPath)) return;

            var files = Directory.GetFiles(config.LocalPath);
            if (files.Length == 0) return;

            using (var client = new SftpClient(config.SshHost, config.SshPort, config.SshUser, config.SshPassword))
            {
                client.Connect();
                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string remoteFilePath = $"{config.RemotePath}/{fileName}";

                    using (var fileStream = File.OpenRead(file))
                    {
                        client.UploadFile(fileStream, remoteFilePath);
                    }
                    _logger.LogInformation($"[UPLOAD] Exitoso: {fileName} -> {remoteFilePath}");
                    
                    // Opcional: Eliminar o mover el archivo local para no resubirlo
                    File.Delete(file); 
                }
                client.Disconnect();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"[UPLOAD ERROR] Hubo un fallo en el hilo de subida: {ex.Message}");
        }
    }

    private void ExecutingDownload(TransferSettings config)
    {
        _logger.LogInformation("[DOWNLOAD] Iniciando hilo de bajada desde Linux...");
        try
        {
            if (!Directory.Exists(config.LocalPath))
            {
                Directory.CreateDirectory(config.LocalPath);
            }

            using (var client = new SftpClient(config.SshHost, config.SshPort, config.SshUser, config.SshPassword))
            {
                client.Connect();
                var files = client.ListDirectory(config.RemotePath);

                foreach (var file in files)
                {
                    // Bloque de código para evitar directorios del sistema . y ..
                    if (!file.IsDirectory && !file.Name.StartsWith("."))
                    {
                        string localFilePath = Path.Combine(config.LocalPath, file.Name);

                        using (var fileStream = File.Create(localFilePath))
                        {
                            client.DownloadFile(file.FullName, fileStream);
                        }
                        _logger.LogInformation($"[DOWNLOAD] Exitoso: {file.FullName} -> {localFilePath}");

                        // Línea para elminiar automáticamente el archivo del Linux remoto tras descargarlo exitosamente
                        //client.DeleteFile(file.FullName);
                    }
                }
                client.Disconnect();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"[DOWNLOAD ERROR] Hubo un fallo en el hilo de bajada: {ex.Message}");
        }
    }
}