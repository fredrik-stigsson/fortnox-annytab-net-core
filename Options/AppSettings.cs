using System.Text.Json;
using System.Text.Json.Serialization;

namespace Annytab.Fortnox.Options;

// This class represent application settings
public class AppSettings {

    #region Variables

    public bool? DetailedErrors { get; set; }
    public Logging? Logging { get; set; }
    public MongoDatabaseOptions? MongoDatabaseOptions { get; set; }
    public SiteOptions? SiteOptions { get; set; }
    public string? AllowedHosts { get; set; } = null;

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<AppSettings>(this);

    } // End of the ToString method

    #endregion

} // End of the class

// This class represent logging
public class Logging {

    #region Variables

    public LogLevel? LogLevel { get; set; } = null;

    #endregion

} // End of the class

// This class represents log level
public class LogLevel {

    #region Variables

    public string? Default { get; set; } = null;
    [JsonPropertyName("Microsoft.AspNetCore")]
    public string? MicrosoftAspNetCore  { get; set; } = null;

    #endregion

} // End of the clas