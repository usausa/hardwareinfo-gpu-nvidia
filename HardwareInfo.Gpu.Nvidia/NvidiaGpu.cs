namespace HardwareInfo.Gpu.Nvidia;

using System.Runtime.InteropServices;
using System.Text;

using static HardwareInfo.Gpu.Nvidia.NativeMethods;

public static class NvidiaGpu
{
    private static readonly Lock Sync = new();

    // ReSharper disable once MemberCanBePrivate.Global
    public static bool IsAvailable { get; private set; }

    public static void Initialize()
    {
        lock (Sync)
        {
            if (IsAvailable)
            {
                return;
            }

            IsAvailable = LoadLibrary() && (NvmlInit() == NvmlReturn.Success);
        }
    }

    private static bool LoadLibrary() =>
        NativeLibrary.TryLoad(NvmlDll, typeof(NvidiaGpu).Assembly, DllImportSearchPath.System32, out _) ||
        NativeLibrary.TryLoad(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "NVIDIA Corporation", "NVSMI", NvmlDll), out _);

    public static void Shutdown()
    {
        lock (Sync)
        {
            if (IsAvailable)
            {
                NvmlShutdown();

                IsAvailable = false;
            }
        }
    }

    public static IReadOnlyList<NvidiaGpuInfo> GetInformation()
    {
        var list = new List<NvidiaGpuInfo>();

        if (IsAvailable && (NvmlDeviceGetCount(out var deviceCount) == NvmlReturn.Success))
        {
            for (uint i = 0; i < deviceCount; i++)
            {
                if (NvmlDeviceGetHandleByIndex(i, out var device) != NvmlReturn.Success)
                {
                    continue;
                }

                var gpu = new NvidiaGpuInfo(device);
                gpu.Update();

                list.Add(gpu);
            }
        }

        return list;
    }

    public static string GetDriverVersion()
    {
        Span<byte> buffer = stackalloc byte[80];
        return IsAvailable && (NvmlSystemGetDriverVersion(buffer, (uint)buffer.Length) == NvmlReturn.Success) ? GetString(buffer) : string.Empty;
    }

    public static string GetNvmlVersion()
    {
        Span<byte> buffer = stackalloc byte[80];
        return IsAvailable && (NvmlSystemGetNVMLVersion(buffer, (uint)buffer.Length) == NvmlReturn.Success) ? GetString(buffer) : string.Empty;
    }

    public static int? GetCudaDriverVersion()
    {
        return IsAvailable && (NvmlSystemGetCudaDriverVersion(out var version) == NvmlReturn.Success) ? version : null;
    }

    private static string GetString(ReadOnlySpan<byte> buffer)
    {
        var end = buffer.IndexOf((byte)0);
        return Encoding.UTF8.GetString(end < 0 ? buffer : buffer[..end]);
    }
}
