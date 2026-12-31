namespace HardwareInfo.Gpu.Nvidia;

public sealed class NvidiaGpuTests
{
    [Fact]
    public void NothingIsReadWithoutInitialize()
    {
        // Act & Assert
        Assert.False(NvidiaGpu.IsAvailable);
        Assert.Empty(NvidiaGpu.GetInformation());
        Assert.Equal(string.Empty, NvidiaGpu.GetDriverVersion());
        Assert.Equal(string.Empty, NvidiaGpu.GetNvmlVersion());
        Assert.Null(NvidiaGpu.GetCudaDriverVersion());
    }

    [Fact]
    public void InitializeDoesNotThrowWithoutDriver()
    {
        // Act
        NvidiaGpu.Initialize();
        NvidiaGpu.Shutdown();

        // Assert
        Assert.False(NvidiaGpu.IsAvailable);
    }
}
