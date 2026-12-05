using Azure;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using SalaryManager.Web.Data;
using System.Security.Cryptography;

internal static class BlobVerification
{
    public static async Task SeedAsync(string fixture)
    {
        var container = new BlobServiceClient("UseDevelopmentStorage=true").GetBlobContainerClient("payslips-demo");
        await container.CreateIfNotExistsAsync();
        await container.GetBlobClient("payslip-demo.db").UploadAsync(fixture, overwrite: true);
        Console.WriteLine("Seeded private local-emulator blob: payslips-demo/payslip-demo.db");
    }

    public static async Task RunAsync(string fixture)
    {
        var client = new BlobServiceClient("UseDevelopmentStorage=true");
        var container = client.GetBlobContainerClient("salary-test-" + Guid.NewGuid().ToString("N"));
        await container.CreateAsync(); // Private by default.
        var blob = container.GetBlobClient("snapshot.db");
        var settings = new Dictionary<string, string?>
        {
            ["Payslip:Source"] = "Blob", ["Payslip:IsDemoData"] = "true",
            ["Payslip:Blob:UseAzurite"] = "true", ["Payslip:Blob:Container"] = container.Name,
            ["Payslip:Blob:Name"] = blob.Name
        };
        var environment = new TestEnvironment();
        IConfiguration Config() => new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var snapshots = new List<string>();
        try
        {
            await blob.UploadAsync(fixture);
            try
            {
                await new BlobClient(blob.Uri).DownloadContentAsync();
                throw new Exception("Anonymous read unexpectedly succeeded.");
            }
            catch (RequestFailedException ex) when (ex.Status is 403 or 401 or 409)
            { Console.WriteLine("PASS: Private blob rejects anonymous download"); }

            var source = await PayslipDatabase.PrepareAsync(Config(), environment);
            snapshots.Add(source.DatabasePath);
            Check(source.IsDemoData, "Demo marker preserved");
            var hash = SHA256.HashData(File.ReadAllBytes(fixture));
            Check(hash.SequenceEqual(SHA256.HashData(File.ReadAllBytes(source.DatabasePath))), "Downloaded SQLite matches source");
            var slip = new PayslipRepository(source.DatabasePath).Get(new DateOnly(2026, 11, 1));
            Check(slip?.NetSalary == 324200, "Downloaded database returns expected payslip");
            using (var connection = new PayslipRepository(source.DatabasePath).OpenReadOnly())
            {
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Allowance";
                try { command.ExecuteNonQuery(); throw new Exception("Write unexpectedly succeeded."); }
                catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode == 8)
                { Console.WriteLine("PASS: Downloaded database rejects writes"); }
            }
            var second = await PayslipDatabase.PrepareAsync(Config(), environment);
            snapshots.Add(second.DatabasePath);
            Check(source.DatabasePath != second.DatabasePath, "Concurrent startups use separate snapshots");

            settings["Payslip:Blob:Name"] = "missing.db";
            try { await PayslipDatabase.PrepareAsync(Config(), environment); throw new Exception("Missing blob accepted."); }
            catch (RequestFailedException ex) when (ex.Status == 404)
            { Console.WriteLine("PASS: Missing blob fails without using an old database"); }
            settings["Payslip:Blob:Name"] = blob.Name;
            await blob.UploadAsync(BinaryData.FromString("not a SQLite database"), overwrite: true);
            try { await PayslipDatabase.PrepareAsync(Config(), environment); throw new Exception("Corrupt database accepted."); }
            catch (Microsoft.Data.Sqlite.SqliteException)
            { Console.WriteLine("PASS: Corrupt download rejected"); }
            Check(hash.SequenceEqual(SHA256.HashData(File.ReadAllBytes(source.DatabasePath))), "Failed restart leaves active snapshot unchanged");
            environment.EnvironmentName = Environments.Production;
            try { await PayslipDatabase.PrepareAsync(Config(), environment); throw new Exception("Azurite accepted in production."); }
            catch (InvalidOperationException)
            { Console.WriteLine("PASS: Azurite credentials forbidden in production"); }
        }
        finally
        {
            await container.DeleteIfExistsAsync();
            foreach (var path in snapshots)
            {
                File.Delete(path);
                Directory.Delete(Path.GetDirectoryName(path)!);
            }
        }
    }

    private static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        Console.WriteLine("PASS: " + label);
    }

    private sealed class TestEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "SalaryManager.Web.Verify";
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
