using MediaBrowser.Controller.Entities;

namespace Shokofin.Extensions;

public static class PersonInfoExtensions {
    /// <summary>
    /// Creates a copy of the person to hand to Jellyfin. The copy is deliberately given a fresh
    /// id, because Jellyfin stores the person id as the primary key of its People table and we
    /// hand the same cached <see cref="PersonInfo"/> instances to the show, season, episode, movie
    /// and video providers. Reusing the id across those items would trigger a "UNIQUE constraint
    /// failed: Peoples.Id" error whenever Jellyfin inserts the same person a second time.
    /// </summary>
    /// <param name="person">The person to clone.</param>
    /// <returns>A clone of <paramref name="person"/> with a fresh id and an independent provider id map.</returns>
    public static PersonInfo Clone(this PersonInfo person)
    {
        var clone = new PersonInfo {
            Name = person.Name,
            Role = person.Role,
            Type = person.Type,
            SortOrder = person.SortOrder,
            ImageUrl = person.ImageUrl,
        };

        // Copy the provider ids into the clone's own dictionary, so Jellyfin can merge additional
        // provider ids into it without mutating the shared cached instance.
        foreach (var (key, value) in person.ProviderIds)
            clone.ProviderIds[key] = value;

        return clone;
    }
}
