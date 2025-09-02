using Blazemotion.Components;

namespace Blazemotion.Internals;

/// <summary>
/// Service for registering and managing compositions.
/// </summary>
public interface ICompositionRegistry
{
    /// <summary>
    /// Gets all registered compositions.
    /// </summary>
    IReadOnlyList<Composition> Compositions { get; }

    /// <summary>
    /// Registers a composition.
    /// </summary>
    /// <param name="composition">The composition to register.</param>
    void RegisterComposition(Composition composition);

    /// <summary>
    /// Unregisters a composition.
    /// </summary>
    /// <param name="composition">The composition to unregister.</param>
    void UnregisterComposition(Composition composition);

    /// <summary>
    /// Gets a composition by name.
    /// </summary>
    /// <param name="name">The name of the composition.</param>
    /// <returns>The composition if found, null otherwise.</returns>
    Composition? GetComposition(string name);

    /// <summary>
    /// Gets the names of all registered compositions.
    /// </summary>
    /// <returns>The composition names.</returns>
    IEnumerable<string> GetCompositionNames();
}

/// <summary>
/// Default implementation of the composition registry.
/// </summary>
internal sealed class CompositionRegistry : ICompositionRegistry
{
    private readonly List<Composition> _compositions = [];

    /// <inheritdoc />
    public IReadOnlyList<Composition> Compositions => _compositions.AsReadOnly();

    /// <inheritdoc />
    public void RegisterComposition(Composition composition)
    {
        if (composition == null)
            throw new ArgumentNullException(nameof(composition));

        // Remove any existing composition with the same name
        _compositions.RemoveAll(c => c.Name == composition.Name);
        _compositions.Add(composition);
    }

    /// <inheritdoc />
    public void UnregisterComposition(Composition composition)
    {
        if (composition != null)
        {
            _compositions.Remove(composition);
        }
    }

    /// <inheritdoc />
    public Composition? GetComposition(string name)
    {
        return _compositions.FirstOrDefault(c => c.Name == name);
    }

    /// <inheritdoc />
    public IEnumerable<string> GetCompositionNames()
    {
        return _compositions.Select(c => c.Name).Distinct();
    }
}
