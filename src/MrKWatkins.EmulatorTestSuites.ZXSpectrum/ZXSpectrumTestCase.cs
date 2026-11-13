namespace MrKWatkins.EmulatorTestSuites.ZXSpectrum;

/// <summary>
/// Base class for test cases that validate ZX Spectrum emulator implementations.
/// </summary>
public abstract class ZXSpectrumTestCase(string id) : TestCase<ZXSpectrumTestHarness>(id)
{
}