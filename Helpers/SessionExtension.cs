using System.Text.Json;

namespace Annytab.Fortnox.Helpers;

// This class handles session serialization and deserialization
public static class SessionExtension {
    
    public static void Set<T>(this ISession session, string key, T value) {

        session.SetString(key, JsonSerializer.Serialize<T>(value));

    } // End of the Set method

    public static T? Get<T>(this ISession session, string key) {
        
        var value = session.GetString(key);
        return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);

    } // End of the Get method

} // End of the class
    