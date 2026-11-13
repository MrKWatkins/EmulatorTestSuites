namespace MrKWatkins.EmulatorTestSuites.M6502;

/// <summary>
/// Base class for test cases that validate M6502 emulator implementations.
/// </summary>
public abstract class TestCase(string id) : TestCase<M6502TestHarness>(id)
{
}