using System.Text.Json;
using System.Text.Json.Serialization;

namespace Annytab.Fortnox.Models;

// This class represent a fortnox response
public class FortnoxResponse<R> {

    #region Variables

    public R? model { get; set; } = default;
    public string? error { get; set; } = null;

    #endregion

    #region Get methods

    // Convert the object to a json string
    public override string ToString() {

        JsonSerializerOptions options = new() {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
        return JsonSerializer.Serialize<FortnoxResponse<R>>(this, options);

    } // End of the ToString method

    #endregion

} // End of the class