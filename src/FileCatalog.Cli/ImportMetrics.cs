using System.Diagnostics;
using System.Text.Json;
using FileCatalog.Core;

namespace FileCatalog.Cli;

public static class ImportMetrics
{
    private static readonly JsonSerializerOptions MetricsJsonOptions = new() { WriteIndented = true };

    public static ImportResult Measure(CatalogImporter importer, CatalogRepository repository, string inputPath, string? metricsPath)
    {
        using Process process = Process.GetCurrentProcess();
        TimeSpan cpu = process.TotalProcessorTime;
        long allocated = GC.GetTotalAllocatedBytes(precise: true);
        int[] collections = [GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)];
        var timer = Stopwatch.StartNew();
        ImportResult result = importer.ImportFile(inputPath, repository);
        timer.Stop();
        process.Refresh();
        var metrics = new
        {
            Added = result.Added, Invalid = result.Errors.Count,
            ElapsedMilliseconds = timer.Elapsed.TotalMilliseconds,
            CpuMilliseconds = (process.TotalProcessorTime - cpu).TotalMilliseconds,
            AllocatedBytes = GC.GetTotalAllocatedBytes(precise: true) - allocated,
            ManagedHeapBytes = GC.GetTotalMemory(forceFullCollection: false),
            WorkingSetBytes = process.WorkingSet64,
            Gen0Collections = GC.CollectionCount(0) - collections[0],
            Gen1Collections = GC.CollectionCount(1) - collections[1],
            Gen2Collections = GC.CollectionCount(2) - collections[2]
        };
        if (metricsPath is not null)
            File.WriteAllText(metricsPath, JsonSerializer.Serialize(metrics, MetricsJsonOptions));
        GC.KeepAlive(repository);
        return result;
    }
}
