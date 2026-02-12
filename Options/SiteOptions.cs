namespace Annytab.Fortnox.Options;

// This class represents site options
public class SiteOptions {

    #region Variables

    public GeneralOptions? GeneralOptions { get; set; } = null;
    public EmailOptions? EmailOptions { get; set; } = null;
    public IDictionary<string, FortnoxIntegration>? FortnoxOptions { get; set; } = null;

    #endregion

} // End of the class

// This class represent general settings
public class GeneralOptions {

    #region Variables

    public string? BaseUrl { get; set; } = null;
    public string? FrontendCulture { get; set; } = null;
    public string? BackendCulture { get; set; } = null;
    public string? RedisConnectionString { get; set; } = "";
    public double? CacheExpirationInMinutes { get; set; } = 240;

    #endregion

} // End of the class

// This class represent email settings
public class EmailOptions {

    #region Variables

    public string? Host { get; set; } = null;
    public int? Port { get; set; } = null;
    public string? Address { get; set; } = null;
    public string? Password { get; set; } = null;
    public bool? UseSsl { get; set; } = null;

    #endregion

} // End of the class

// This class represent a fortnox integration
public class FortnoxIntegration {

    #region Variables

    public string? ClientId { get; set; } = null;
    public string? ClientSecret { get; set; } = null;
    
    #endregion

} // End of the class