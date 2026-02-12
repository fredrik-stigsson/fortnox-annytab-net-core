namespace System;

// This class includes string methods
public static class StringExtension {
    
    // Get the string or a default value
    public static string GetValueOrDefault(this string? value, string defaultValue = "") {

        // Return the string or a default value if null
        return string.IsNullOrEmpty(value) ? defaultValue : value;

    } // End of the GetValueOrDefault method

} // End of the class