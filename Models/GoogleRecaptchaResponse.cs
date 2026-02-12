using System.Text.Json.Serialization;

namespace Annytab.Fortnox.Models;

public class GoogleRecaptchaResponse {

    #region Variables

    public bool? success { get; set; } = null;
    public DateTime? challenge_ts { get; set; } = null;
    public string? hostname { get; set; } = null;
    public decimal? score { get; set; } = null;
    [JsonPropertyName("error-codes")]
    public string[]? error_codes { get; set; } = null;

    #endregion

} // End of the class