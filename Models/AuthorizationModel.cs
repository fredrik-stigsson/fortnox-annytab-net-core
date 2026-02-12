using System.Text.Json;
using System.Text.Json.Serialization;

namespace Annytab.Fortnox.Models;

// This class represent authorization
public class AuthorizationModel {

    #region Variables

    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; } = null;
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; } = null;
    [JsonPropertyName("scope")]
    public string? Scope { get; set; } = null;
    [JsonPropertyName("expires_in")]
    public int? ExpiresIn { get; set; } = null;
    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; } = null;

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<AuthorizationModel>(this);

    } // End of the ToString method

    #endregion

} // End of class