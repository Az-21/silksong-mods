using System;
using System.Collections.Generic;

using UnityEngine;

using Object = UnityEngine.Object;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Provides helpers for locating loaded Unity assets without introducing game-specific dependencies.</summary>
public static class UnityAssetLookup
{
    /// <summary>Finds the first loaded Unity asset of type <typeparamref name="T" /> whose name matches <paramref name="name" /> using ordinal comparison. Allocates and scans all loaded objects of type <typeparamref name="T" />; do not call per frame. Must be called on the Unity main thread.</summary>
    /// <typeparam name="T">Unity object type to search.</typeparam>
    /// <param name="name">Exact asset name to match.</param>
    /// <returns>The first matching loaded asset, or <see langword="null" /> when no match is currently loaded.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name" /> is <see langword="null" /> or whitespace.</exception>
    public static T? FindLoadedByName<T>(string name) where T : Object
    {
        string validName = Guard.NotNullOrWhiteSpace(name, nameof(name), "Asset name");

        T[] assets = Resources.FindObjectsOfTypeAll<T>();
        for (int i = 0; i < assets.Length; i++)
        {
            T candidate = assets[i];
            if (candidate != null && string.Equals(candidate.name, validName, StringComparison.Ordinal))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Finds multiple loaded Unity assets of type <typeparamref name="T" /> in a single <see cref="Resources.FindObjectsOfTypeAll{T}" /> scan using ordinal name comparison. Do not call per frame. Must be called on the Unity main thread.</summary>
    /// <typeparam name="T">Unity object type to search.</typeparam>
    /// <param name="names">Exact asset names to match.</param>
    /// <param name="results">Output buffer aligned with <paramref name="names" />; must have length at least <paramref name="names" />.<see cref="IReadOnlyCollection{T}.Count" />.</param>
    /// <returns>The number of requested names matched in the scan.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="names" /> or <paramref name="results" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="results" /> is shorter than <paramref name="names" />.</exception>
    public static int FindLoadedByNames<T>(IReadOnlyList<string> names, T?[] results) where T : Object
    {
        if (names is null) { throw new ArgumentNullException(nameof(names)); }

        if (results is null) { throw new ArgumentNullException(nameof(results)); }

        if (results.Length < names.Count)
        {
            throw new ArgumentException("Results buffer must be at least as long as names.", nameof(results));
        }

        int targetCount = names.Count;
        for (int i = 0; i < targetCount; i++) { results[i] = null; }

        if (targetCount == 0) { return 0; }

        int matched = 0;
        T[] assets = Resources.FindObjectsOfTypeAll<T>();
        for (int i = 0; i < assets.Length && matched < targetCount; i++)
        {
            T candidate = assets[i];
            if (candidate == null) { continue; }

            string candidateName = candidate.name;
            for (int j = 0; j < targetCount; j++)
            {
                if (results[j] != null) { continue; }

                if (!string.Equals(candidateName, names[j], StringComparison.Ordinal)) { continue; }

                results[j] = candidate;
                matched++;
                break;
            }
        }

        return matched;
    }
}
