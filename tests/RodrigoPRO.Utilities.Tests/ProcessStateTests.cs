namespace RodrigoPRO.Utilities.Tests;

/// <summary>
/// Tests that change process-wide state (working directory, environment variables read by every test)
/// and therefore must not run in parallel with other tests.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ProcessStateTests
{
    public const string Name = "Process state";
}
