namespace Annytab.Fortnox.Helpers;

// This class includes static helper methods
public static class Tools {
    
    // Get a country name
    public static string GetCountryName(string countryCode) {

        if(countryCode == "NO") {
            return "Norge";
        }
        else if (countryCode == "DK") {
            return "Danmark";
        }
        else {
            return "Sverige";
        }

    } // End of the GetCountryName method

} // End of the class