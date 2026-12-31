namespace HardwareInfo.Gpu.Nvidia;

using static HardwareInfo.Gpu.Nvidia.NativeMethods;

public sealed class EnumsTests
{
    [Theory]
    [InlineData(5, GpuBrand.GeForce)]
    [InlineData(8, GpuBrand.NvidiaVpc)]
    [InlineData(9, GpuBrand.NvidiaVcs)]
    [InlineData(10, GpuBrand.NvidiaVws)]
    [InlineData(12, GpuBrand.QuadroRtx)]
    [InlineData(13, GpuBrand.NvidiaRtx)]
    [InlineData(14, GpuBrand.Nvidia)]
    [InlineData(15, GpuBrand.GeForceRtx)]
    [InlineData(16, GpuBrand.TitanRtx)]
    [InlineData(18, GpuBrand.NvidiaVGameDev)]
    public void BrandMatchesHeader(int value, GpuBrand expected) =>
        Assert.Equal(expected, (GpuBrand)value);

    [Fact]
    public void BrandHasSameValuesAsNative() =>
        Assert.Equal(Enum.GetValues<NvmlBrandType>().Select(static x => (int)x), Enum.GetValues<GpuBrand>().Select(static x => (int)x));

    [Fact]
    public void ArchitectureHasSameValuesAsNative() =>
        Assert.Equal(Enum.GetValues<NvmlDeviceArchitecture>().Select(static x => (uint)x), Enum.GetValues<GpuArchitecture>().Select(static x => (uint)x));

    [Fact]
    public void PerformanceStateHasSameValuesAsNative() =>
        Assert.Equal(Enum.GetValues<NvmlPstates>().Select(static x => (int)x), Enum.GetValues<GpuPerformanceState>().Select(static x => (int)x));
}
