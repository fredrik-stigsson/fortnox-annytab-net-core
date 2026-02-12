using System.Text.Json;

namespace Annytab.Fortnox.Models;

// This class represent response data
public class ResponseDataModel {

    #region variables

    public bool? Success { get; set; } = null;
    public string? Message { get; set; } = null;
    public string? Url { get; set; } = null;

    #endregion

    #region Constructors

    // Create a new instance
    public ResponseDataModel(bool success, string message, string url = "") {

        // Set values for instance variables
        this.Success = success;
        this.Message = message;
        this.Url = url;

    } // End of the constructor

    #endregion

    #region Get methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ResponseDataModel>(this);

    } // End of the ToString method

    #endregion

} // End of the class