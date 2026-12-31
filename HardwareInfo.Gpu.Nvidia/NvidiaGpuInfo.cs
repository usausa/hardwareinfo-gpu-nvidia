namespace HardwareInfo.Gpu.Nvidia;

using System.Text;

using static HardwareInfo.Gpu.Nvidia.NativeMethods;

public sealed class NvidiaGpuInfo
{
    private readonly nint device;

    private readonly uint?[] fanSpeeds;

    private static bool useLegacyThrottleReasons;

    //--------------------------------------------------------------------
    // Static properties
    //--------------------------------------------------------------------

    // ReSharper disable CommentTypo
    // ReSharper disable IdentifierTypo

    // GPU Name: ex. "NVIDIA GeForce RTX 4090"
    public string Name { get; }

    // GPU unique UUID: ex. "GPU-xxxxxxxx-xxxx-..."
    public string Uuid { get; }

    // Serial number (empty string for unsupported models)
    public string Serial { get; }

    // VBIOS version
    public string VbiosVersion { get; }

    // GPU brand type
    public GpuBrand Brand { get; }

    // GPU architecture
    public GpuArchitecture Architecture { get; }

    // CUDA Compute Capability major number
    public int? ComputeCapabilityMajor { get; }

    // CUDA Compute Capability minor number
    public int? ComputeCapabilityMinor { get; }

    // CUDA core count
    public uint? CoreCount { get; }

    // PCI Bus ID string: ex. "0000:01:00.0"
    public string PciBusId { get; }

    // Maximum PCIe link generation
    public uint? MaxPcieLinkGeneration { get; }

    // Maximum PCIe lane width
    public uint? MaxPcieLinkWidth { get; }

    // Maximum Graphics clock in MHz
    public uint? MaxClockGraphics { get; }

    // Maximum SM clock in MHz
    public uint? MaxClockSm { get; }

    // Maximum Memory clock in MHz
    public uint? MaxClockMemory { get; }

    // Maximum Video clock in MHz
    public uint? MaxClockVideo { get; }

    // ReSharper restore IdentifierTypo
    // ReSharper disable CommentTypo

    //--------------------------------------------------------------------
    // Fan
    //--------------------------------------------------------------------

    public uint FanCount { get; }

    //--------------------------------------------------------------------
    // Dynamic properties
    //--------------------------------------------------------------------

    // ReSharper disable CommentTypo

    public uint? GpuUtilization { get; private set; }
    public uint? MemoryUtilization { get; private set; }

    public ulong? MemoryTotal { get; private set; }
    public ulong? MemoryFree { get; private set; }
    public ulong? MemoryUsed { get; private set; }

    public uint? PowerUsage { get; private set; }
    public uint? PowerLimit { get; private set; }

    // Power limit default value in mW
    public uint? PowerLimitDefault { get; private set; }

    // Power limit minimum value in mW
    public uint? PowerLimitMin { get; private set; }

    // Power limit maximum value in mW
    public uint? PowerLimitMax { get; private set; }

    public uint? Temperature { get; private set; }

    // Memory temperature in Celsius (null for unsupported models)
    public uint? MemoryTemperature { get; private set; }

    public uint? ClockGraphics { get; private set; }
    public uint? ClockSm { get; private set; }
    public uint? ClockMemory { get; private set; }
    public uint? ClockVideo { get; private set; }

    public uint? PcieThroughputTx { get; private set; }
    public uint? PcieThroughputRx { get; private set; }

    // NVENC encoder utilization in percent
    public uint? EncoderUtilization { get; private set; }

    // NVDEC decoder utilization in percent
    public uint? DecoderUtilization { get; private set; }

    // Performance state (P0-P15/Unknown)
    public GpuPerformanceState PerformanceState { get; private set; }

    // Clock throttle reason bit flags
    public ulong? ThrottleReasons { get; private set; }

    // Current PCIe link generation
    public uint? PcieLinkGeneration { get; private set; }

    // Current PCIe lane width
    public uint? PcieLinkWidth { get; private set; }

    // ReSharper restore CommentTypo

    //--------------------------------------------------------------------
    // Constructor
    //--------------------------------------------------------------------

    internal NvidiaGpuInfo(nint device)
    {
        this.device = device;

        Span<byte> buffer = stackalloc byte[256];

        Name = ReadString(NvmlDeviceGetName(device, buffer, (uint)buffer.Length), buffer);
        Uuid = ReadString(NvmlDeviceGetUUID(device, buffer, (uint)buffer.Length), buffer);
        Serial = ReadString(NvmlDeviceGetSerial(device, buffer, (uint)buffer.Length), buffer);
        VbiosVersion = ReadString(NvmlDeviceGetVbiosVersion(device, buffer, (uint)buffer.Length), buffer);

        if (NvmlDeviceGetBrand(device, out var brand) == NvmlReturn.Success)
        {
            Brand = (GpuBrand)(int)brand;
        }

        if (NvmlDeviceGetArchitecture(device, out var arch) == NvmlReturn.Success)
        {
            Architecture = (GpuArchitecture)(uint)arch;
        }
        else
        {
            Architecture = GpuArchitecture.Unknown;
        }

        var ret = NvmlDeviceGetCudaComputeCapability(device, out var major, out var minor);
        ComputeCapabilityMajor = ReadValue(ret, major);
        ComputeCapabilityMinor = ReadValue(ret, minor);

        CoreCount = ReadValue(GetCoreCount(out var cores), cores);

        PciBusId = NvmlDeviceGetPciInfo(device, out var pci) == NvmlReturn.Success ? pci.BusId : string.Empty;

        MaxPcieLinkGeneration = ReadValue(NvmlDeviceGetMaxPcieLinkGeneration(device, out var maxGen), maxGen);
        MaxPcieLinkWidth = ReadValue(NvmlDeviceGetMaxPcieLinkWidth(device, out var maxWidth), maxWidth);

        MaxClockGraphics = ReadValue(NvmlDeviceGetMaxClockInfo(device, NvmlClockType.Graphics, out var mc0), mc0);
        MaxClockSm = ReadValue(NvmlDeviceGetMaxClockInfo(device, NvmlClockType.Sm, out var mc1), mc1);
        MaxClockMemory = ReadValue(NvmlDeviceGetMaxClockInfo(device, NvmlClockType.Mem, out var mc2), mc2);
        MaxClockVideo = ReadValue(NvmlDeviceGetMaxClockInfo(device, NvmlClockType.Video, out var mc3), mc3);

        if (GetFanCount(out var fanCount) == NvmlReturn.Success)
        {
            FanCount = fanCount;
        }

        fanSpeeds = new uint?[FanCount];
    }

    private NvmlReturn GetCoreCount(out uint cores)
    {
        try
        {
            return NvmlDeviceGetNumGpuCores(device, out cores);
        }
        catch (EntryPointNotFoundException)
        {
            cores = 0;
            return NvmlReturn.FunctionNotFound;
        }
    }

    private NvmlReturn GetFanCount(out uint fanCount)
    {
        try
        {
            return NvmlDeviceGetNumFans(device, out fanCount);
        }
        catch (EntryPointNotFoundException)
        {
            fanCount = 0;
        }

        while (NvmlDeviceGetFanSpeed(device, fanCount, out _) == NvmlReturn.Success)
        {
            fanCount++;
        }

        return NvmlReturn.Success;
    }

    //--------------------------------------------------------------------
    // Fan
    //--------------------------------------------------------------------

    public uint? GetFanSpeed(int index) => (index >= 0) && (index < FanCount) ? fanSpeeds[index] : null;

    //--------------------------------------------------------------------
    // Update
    //--------------------------------------------------------------------

    public bool Update()
    {
        var updated = false;

        var ret = NvmlDeviceGetUtilizationRates(device, out var utilization);
        GpuUtilization = ReadValue(ret, utilization.Gpu, ref updated);
        MemoryUtilization = ReadValue(ret, utilization.Memory, ref updated);

        ret = NvmlDeviceGetMemoryInfo(device, out var memory);
        MemoryTotal = ReadValue(ret, memory.Total, ref updated);
        MemoryFree = ReadValue(ret, memory.Free, ref updated);
        MemoryUsed = ReadValue(ret, memory.Used, ref updated);

        PowerUsage = ReadValue(NvmlDeviceGetPowerUsage(device, out var powerUsage), powerUsage, ref updated);
        PowerLimit = ReadValue(NvmlDeviceGetEnforcedPowerLimit(device, out var powerLimit), powerLimit, ref updated);
        PowerLimitDefault = ReadValue(NvmlDeviceGetPowerManagementDefaultLimit(device, out var defLimit), defLimit, ref updated);

        ret = NvmlDeviceGetPowerManagementLimitConstraints(device, out var minLimit, out var maxLimit);
        PowerLimitMin = ReadValue(ret, minLimit, ref updated);
        PowerLimitMax = ReadValue(ret, maxLimit, ref updated);

        Temperature = ReadValue(NvmlDeviceGetTemperature(device, NvmlTemperatureSensors.Gpu, out var temperature), temperature, ref updated);
        MemoryTemperature = ReadValue(GetMemoryTemperature(out var memTemp), memTemp, ref updated);

        for (var i = 0u; i < FanCount; i++)
        {
            fanSpeeds[i] = ReadValue(NvmlDeviceGetFanSpeed(device, i, out var fanSpeed), fanSpeed, ref updated);
        }

        ClockGraphics = ReadValue(NvmlDeviceGetClockInfo(device, NvmlClockType.Graphics, out var clock0), clock0, ref updated);
        ClockSm = ReadValue(NvmlDeviceGetClockInfo(device, NvmlClockType.Sm, out var clock1), clock1, ref updated);
        ClockMemory = ReadValue(NvmlDeviceGetClockInfo(device, NvmlClockType.Mem, out var clock2), clock2, ref updated);
        ClockVideo = ReadValue(NvmlDeviceGetClockInfo(device, NvmlClockType.Video, out var clock3), clock3, ref updated);

        PcieThroughputTx = ReadValue(NvmlDeviceGetPcieThroughput(device, NvmlPcieUtilCounter.TxBytes, out var txBytes), txBytes, ref updated);
        PcieThroughputRx = ReadValue(NvmlDeviceGetPcieThroughput(device, NvmlPcieUtilCounter.RxBytes, out var rxBytes), rxBytes, ref updated);

        EncoderUtilization = ReadValue(NvmlDeviceGetEncoderUtilization(device, out var encUtil, out _), encUtil, ref updated);
        DecoderUtilization = ReadValue(NvmlDeviceGetDecoderUtilization(device, out var decUtil, out _), decUtil, ref updated);

        PerformanceState = ReadValue(NvmlDeviceGetPerformanceState(device, out var pState), (GpuPerformanceState)(int)pState, ref updated) ?? GpuPerformanceState.Unknown;

        ThrottleReasons = ReadValue(GetThrottleReasons(out var reasons), reasons, ref updated);

        PcieLinkGeneration = ReadValue(NvmlDeviceGetCurrPcieLinkGeneration(device, out var linkGen), linkGen, ref updated);
        PcieLinkWidth = ReadValue(NvmlDeviceGetCurrPcieLinkWidth(device, out var linkWidth), linkWidth, ref updated);

        return updated;
    }

    private NvmlReturn GetMemoryTemperature(out uint temperature)
    {
        var field = new NvmlFieldValue { FieldId = NVML_FI_DEV_MEMORY_TEMP };
        var ret = NvmlDeviceGetFieldValues(device, 1, ref field);
        temperature = (uint)field.Value;
        return ret == NvmlReturn.Success ? field.Return : ret;
    }

    private NvmlReturn GetThrottleReasons(out ulong reasons)
    {
        if (!useLegacyThrottleReasons)
        {
            try
            {
                return NvmlDeviceGetCurrentClocksEventReasons(device, out reasons);
            }
            catch (EntryPointNotFoundException)
            {
                useLegacyThrottleReasons = true;
            }
        }

        return NvmlDeviceGetCurrentClocksThrottleReasons(device, out reasons);
    }

    //--------------------------------------------------------------------
    // Helper
    //--------------------------------------------------------------------

    private static T? ReadValue<T>(NvmlReturn ret, T value)
        where T : struct => ret == NvmlReturn.Success ? value : null;

    private static T? ReadValue<T>(NvmlReturn ret, T value, ref bool updated)
        where T : struct
    {
        updated |= ret == NvmlReturn.Success;
        return ReadValue(ret, value);
    }

    private static string ReadString(NvmlReturn ret, ReadOnlySpan<byte> buffer)
    {
        if (ret != NvmlReturn.Success)
        {
            return string.Empty;
        }

        var end = buffer.IndexOf((byte)0);
        return Encoding.UTF8.GetString(end < 0 ? buffer : buffer[..end]);
    }
}
