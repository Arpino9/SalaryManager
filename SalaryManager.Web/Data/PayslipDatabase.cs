using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.Data.Sqlite;
using SalaryManager.Domain.Entities;

namespace SalaryManager.Web.Data;

public static class PayslipDatabase
{
    public static async Task<PayslipSource> PrepareAsync(IConfiguration config, IHostEnvironment environment,
        CancellationToken cancellationToken = default)
    {
        var mode = config["Payslip:Source"] ?? "Local";
        if (mode.Equals("Local", StringComparison.OrdinalIgnoreCase))
        {
            var configured = config["Payslip:DatabasePath"];
            if (string.IsNullOrWhiteSpace(configured))
                throw new InvalidOperationException("Payslip:DatabasePath が未設定です。./Start-Web.ps1 または Payslip__DatabasePath を使用してください。");
            var path = Path.GetFullPath(configured, environment.ContentRootPath);
            if (!File.Exists(path)) throw new FileNotFoundException("給与明細DBがありません。DBパスを確認してください。", path);
            var demoPath = Path.GetFullPath("../artifacts/payslip-demo.db", environment.ContentRootPath);
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return new(path, config.GetValue<bool>("Payslip:IsDemoData") || string.Equals(path, demoPath, comparison));
        }
        if (!mode.Equals("Blob", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Payslip:Source は Local または Blob を指定してください。");

        var container = config["Payslip:Blob:Container"];
        var name = config["Payslip:Blob:Name"];
        if (string.IsNullOrWhiteSpace(container) || string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("BlobのContainerとNameを設定してください。");

        var options = new BlobClientOptions();
        options.Retry.MaxRetries = 3;
        options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);
        BlobServiceClient service;
        if (config.GetValue<bool>("Payslip:Blob:UseAzurite"))
        {
            if (!environment.IsDevelopment())
                throw new InvalidOperationException("AzuriteはDevelopment環境でのみ利用できます。");
            service = new BlobServiceClient("UseDevelopmentStorage=true", options);
        }
        else
        {
            if (!Uri.TryCreate(config["Payslip:Blob:ServiceUri"], UriKind.Absolute, out var uri)
                || uri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(uri.Query)
                || !string.IsNullOrEmpty(uri.UserInfo))
                throw new InvalidOperationException("BlobのServiceUriには資格情報を含まないHTTPS URLを指定してください。");
            service = new BlobServiceClient(uri, new DefaultAzureCredential(), options);
        }

        // A separate cache per process prevents concurrent instances replacing an open SQLite file.
        // Never place downloaded payroll files under wwwroot or the deployment directory.
        var directory = Path.Combine(Path.GetTempPath(), "SalaryManager", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var target = Path.Combine(directory, "payslip.sqlite");
        var pending = target + ".download";
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromMinutes(2));
            await service.GetBlobContainerClient(container).GetBlobClient(name).DownloadToAsync(pending, timeout.Token);
            Validate(pending);
            File.Move(pending, target);
            return new(target, config.GetValue<bool>("Payslip:IsDemoData"));
        }
        catch
        {
            if (File.Exists(pending)) File.Delete(pending);
            Directory.Delete(directory);
            throw; // No fallback to another database or an old snapshot.
        }
    }

    private static void Validate(string path)
    {
        using var connection = new PayslipRepository(path).OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA quick_check";
        if (!string.Equals(Convert.ToString(command.ExecuteScalar()), "ok", StringComparison.Ordinal))
            throw new InvalidDataException("取得したSQLiteの整合性チェックに失敗しました。");
        foreach (var (table, columns) in new[]
        {
            ("Allowance", AllowanceValueEntity.ValueColumns),
            ("Deduction", DeductionEntity.ValueColumns)
        })
        {
            command.CommandText = $"SELECT YearMonth, Remarks, {string.Join(',', columns)} FROM {table} LIMIT 0";
            using var reader = command.ExecuteReader();
        }
    }
}
