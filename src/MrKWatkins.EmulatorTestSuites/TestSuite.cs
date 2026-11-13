namespace MrKWatkins.EmulatorTestSuites;

/// <summary>
/// Base class for emulator test suites.
/// </summary>
/// <param name="name">The name of the test suite.</param>
/// <param name="source">The URI indicating the source of the test suite.</param>
public abstract class TestSuite(string name, Uri source)
{

    /// <summary>
    /// Gets the name of the test suite.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets the URL indicating the source of the original test suite.
    /// </summary>
    public Uri Source { get; } = source;

    [MustDisposeResource]
    protected Stream OpenResource(string resource) => OpenResource(GetType(), resource);

    [MustDisposeResource]
    private static Stream OpenResource(Type type, string resource) =>
        type.Assembly.GetManifestResourceStream(type, resource) ?? throw new InvalidOperationException($"Resource {resource} not found for {type.FullName}.");
}