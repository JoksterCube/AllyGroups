using System.Collections.Generic;

namespace JoksterCube.AllyGroups.Models;

internal class AllyState
{
    internal HashSet<ZDOID> Followers { get; set; } = new();

    internal ZDOID LastMount { get; set; }

    internal uint Version { get; set; }

    public override string ToString() =>
        $"Followers: {string.Join(", ", Followers)}; Last Mount: {LastMount}; Version: {Version};";
}
