namespace MrKWatkins.EmulatorTestSuites.Z80;

/// <summary>
/// Base class for test cases that validate Z80 emulator implementations.
/// </summary>
public abstract class TestCase(string id) : TestCase<Z80TestHarness>(id)
{
}