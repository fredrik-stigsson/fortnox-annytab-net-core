using System.Net;
using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Annytab.Fortnox.Client.Models;

namespace Annytab.Fortnox.Models;

// This class represents a client
[BsonIgnoreExtraElements]
public class ClientModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null;
    public string? Email { get; set; } = null;
    public string? Password { get; set; } = null;
    public string? Role { get; set; } = null;
    public DateTime? AddedDate { get; set; } = null;
    public DateTime? UpdatedDate { get; set; } = null;
    public IDictionary<string, AuthorizationModel>? Integration { get; set; } = null;

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ClientModel>(this);

    } // End of the ToString method

    #endregion

} // End of class