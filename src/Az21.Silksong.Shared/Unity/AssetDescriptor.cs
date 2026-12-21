using System;

namespace Az21.Silksong.Shared.Unity;

/// <summary>Pairs a Unity asset's loaded name with its Addressables key.</summary>
public readonly struct AssetDescriptor : IEquatable<AssetDescriptor>
{
    /// <summary>Initializes an asset descriptor with a non-blank name and Addressables address.</summary>
    /// <param name="name">Exact asset name used when searching loaded objects or logging.</param>
    /// <param name="address">Addressables key passed when loading the asset asynchronously.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name" /> or <paramref name="address" /> is <see langword="null" /> or whitespace.</exception>
    public AssetDescriptor(string name, string address)
    {
        Name = Guard.NotNullOrWhiteSpace(name, nameof(name), "Asset name");
        Address = Guard.NotNullOrWhiteSpace(address, nameof(address), "Asset address");
    }

    /// <summary>Gets the exact asset name.</summary>
    public string Name { get; }

    /// <summary>Gets the Addressables key for the asset.</summary>
    public string Address { get; }

    /// <inheritdoc />
    public bool Equals(AssetDescriptor other) =>
        string.Equals(Name, other.Name, StringComparison.Ordinal)
        && string.Equals(Address, other.Address, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is AssetDescriptor other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() =>
        HashCode.Combine(StringComparer.Ordinal.GetHashCode(Name), StringComparer.Ordinal.GetHashCode(Address));

    /// <inheritdoc />
    public override string ToString() => $"{Name} ({Address})";

    /// <summary>Returns <see langword="true" /> when both descriptors have equal names and addresses.</summary>
    public static bool operator ==(AssetDescriptor left, AssetDescriptor right) => left.Equals(right);

    /// <summary>Returns <see langword="true" /> when the descriptors differ.</summary>
    public static bool operator !=(AssetDescriptor left, AssetDescriptor right) => !left.Equals(right);
}
