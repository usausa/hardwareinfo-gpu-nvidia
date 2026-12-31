namespace HardwareInfo.Gpu.Nvidia;

#pragma warning disable CA1008
#pragma warning disable CA1027
#pragma warning disable CA1028
// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
public enum GpuBrand
{
    Unknown = 0,
    Quadro = 1,
    Tesla = 2,
    NVS = 3,
    Grid = 4,
    GeForce = 5,
    Titan = 6,
    NvidiaVApps = 7,
    NvidiaVpc = 8,
    NvidiaVcs = 9,
    NvidiaVws = 10,
    NvidiaCloudGaming = 11,
    QuadroRtx = 12,
    NvidiaRtx = 13,
    Nvidia = 14,
    GeForceRtx = 15,
    TitanRtx = 16,
    NvidiaDla = 17,
    NvidiaVGameDev = 18,
    NvidiaNpu = 19
}

public enum GpuArchitecture : uint
{
    Kepler = 2,
    Maxwell = 3,
    Pascal = 4,
    Volta = 5,
    Turing = 6,
    Ampere = 7,
    Ada = 8,
    Hopper = 9,
    Blackwell = 10,
    Dla = 11,
    Dla2 = 12,
    Rubin = 13,
    Npu3 = 15,
    Unknown = 0xFFFFFFFF
}

public enum GpuPerformanceState
{
    P0 = 0,
    P1 = 1,
    P2 = 2,
    P3 = 3,
    P4 = 4,
    P5 = 5,
    P6 = 6,
    P7 = 7,
    P8 = 8,
    P9 = 9,
    P10 = 10,
    P11 = 11,
    P12 = 12,
    P13 = 13,
    P14 = 14,
    P15 = 15,
    Unknown = 32
}
// ReSharper restore IdentifierTypo
// ReSharper restore InconsistentNaming
#pragma warning restore CA1028
#pragma warning restore CA1027
#pragma warning restore CA1008
