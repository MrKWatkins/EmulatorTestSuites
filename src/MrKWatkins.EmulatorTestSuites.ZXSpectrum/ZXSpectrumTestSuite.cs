namespace MrKWatkins.EmulatorTestSuites.ZXSpectrum;

/// <summary>
/// Base class for test suites that provide <see cref="ZXSpectrumTestCase" />s for ZX Spectrum emulator implementations.
/// </summary>
/// <seealso href="https://mrkwatkins.github.io/EmulatorTestSuites/ZXSpectrum/ZXSpectrum.html">Documentation</seealso>
/// <param name="name">The name of the test suite.</param>
/// <param name="source">The URI indicating the source of the test suite.</param>
public abstract class ZXSpectrumTestSuite(string name, Uri source) : TestSuite(name, source)
{
}