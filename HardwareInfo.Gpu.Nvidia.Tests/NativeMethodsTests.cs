namespace HardwareInfo.Gpu.Nvidia;

using System.Reflection;
using System.Runtime.InteropServices;

using static HardwareInfo.Gpu.Nvidia.NativeMethods;

public sealed class NativeMethodsTests
{
    public static TheoryData<Type, int> Structures => new()
    {
        { typeof(NvmlUtilization), 8 },
        { typeof(NvmlMemory), 24 },
        { typeof(NvmlPciInfo), 68 },
        { typeof(NvmlFieldValue), 40 }
    };

    [Theory]
    [MemberData(nameof(Structures))]
    public void StructureSizeMatchesHeader(Type type, int expected) =>
        Assert.Equal(expected, Marshal.SizeOf(type));

    [Theory]
    [InlineData(nameof(NvmlFieldValue.FieldId), 0)]
    [InlineData(nameof(NvmlFieldValue.ScopeId), 4)]
    [InlineData(nameof(NvmlFieldValue.Timestamp), 8)]
    [InlineData(nameof(NvmlFieldValue.LatencyUsec), 16)]
    [InlineData(nameof(NvmlFieldValue.ValueType), 24)]
    [InlineData(nameof(NvmlFieldValue.Return), 28)]
    [InlineData(nameof(NvmlFieldValue.Value), 32)]
    public void FieldValueOffsetMatchesHeader(string name, int expected) =>
        Assert.Equal(expected, Marshal.OffsetOf<NvmlFieldValue>(name).ToInt32());

    [Fact]
    public void LibraryIsSearchedOnlyInSystem32() =>
        Assert.Equal(DllImportSearchPath.System32, typeof(NvidiaGpu).Assembly.GetCustomAttribute<DefaultDllImportSearchPathsAttribute>()?.Paths);
}
