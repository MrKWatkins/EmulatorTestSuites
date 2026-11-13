namespace MrKWatkins.EmulatorTestSuites.Z80;

/// <summary>
/// Base class for test suites that provide <see cref="TestCase" />s for Z80 emulator implementations.
/// </summary>
/// <seealso href="https://mrkwatkins.github.io/EmulatorTestSuites/Z80/Z80.html">Documentation</seealso>
/// <param name="name">The name of the test suite.</param>
/// <param name="source">The URI indicating the source of the test suite.</param>
public abstract class TestSuite(string name, Uri source) : global::MrKWatkins.EmulatorTestSuites.TestSuite(name, source)
{
}