namespace SftpTransferService;

public class TransferSettings
{
    public string SshHost { get; set; } = string.Empty;
    public int SshPort { get; set; }
    public string SshUser { get; set; } = string.Empty;
    public string SshPassword { get; set; } = string.Empty;
    public string LocalPath { get; set; } = string.Empty;
    public string RemotePath { get; set; } = string.Empty;
    public int IntervalSeconds { get; set; }
    public bool EnableUpload { get; set; }
    public bool EnableDownload { get; set; }
}