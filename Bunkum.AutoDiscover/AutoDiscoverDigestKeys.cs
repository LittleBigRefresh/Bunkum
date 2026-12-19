using Newtonsoft.Json;

namespace Bunkum.AutoDiscover;

/// <summary>
/// The digest keys clients should be patched with to connect to an LBP server, one for each kind of digest.
/// </summary>
[JsonObject(MemberSerialization.OptIn)]
public class AutoDiscoverDigestKeys
{
    /// <summary>
    /// The key for SHA-1 digests, used by the PS3, PS Vita and PSP games.
    /// </summary>
    [JsonProperty("sha1", NullValueHandling = NullValueHandling.Ignore)]
    public string? Sha1 { get; init; }

    /// <summary>
    /// The key for HMAC digests, used by the PS4 games.
    /// </summary>
    [JsonProperty("hmac", NullValueHandling = NullValueHandling.Ignore)]
    public string? Hmac { get; init; }
}
