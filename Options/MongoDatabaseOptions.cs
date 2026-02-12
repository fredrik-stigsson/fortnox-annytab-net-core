namespace Annytab.Fortnox.Options;

// This class represents mongo database options
public class MongoDatabaseOptions {

    #region Variables

    public string? ConnectionString { get; set; }
    public string? DatabaseName { get; set; }

    #endregion

    #region Constructors

    /// Create a new instance
    public MongoDatabaseOptions() {

        // Set values for instance variables
        this.ConnectionString = null;
        this.DatabaseName = null;

    } // End of the constructor

    #endregion
    
} // End of the class