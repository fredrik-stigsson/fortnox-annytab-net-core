using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;
using Annytab.Fortnox.Options;
using Annytab.Fortnox.Models;

namespace Annytab.Fortnox.Services;

// This class represent a fortnox service
public class FortnoxService {

    #region Variables

    private readonly HttpClient Client;
    private readonly SiteOptions SiteOptions;
    private readonly JsonSerializerOptions JsonOptions;
    private readonly Random RandomGenerator;
    private readonly int BaseDelay = 1000;
    private readonly int MaxRetries = 3;
    
    #endregion

    #region Constructors

    // Create a new repository
    public FortnoxService(IHttpClientFactory client_factory, IOptions<SiteOptions> siteOptions) {

        // Set values for instance variables
        this.Client = client_factory.CreateClient("Default");
        this.SiteOptions = siteOptions.Value;
        this.JsonOptions = new() {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
        this.RandomGenerator = new Random();

        // Set values for the client
        this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        
    } // End of the constructor

    #endregion

    #region Authorization

    // Activate the integration and get credentials
    public async Task<FortnoxResponse<R>> ActivateIntegration<R>(string name, string code, string redirect_uri) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        // The body shall be sent by using the "application/x-www-form-urlencoded" format, with a character encoding of UTF-8
        IDictionary<string, string> content = new Dictionary<string, string>();
        content.Add("grant_type", "authorization_code");
        content.Add("code", code);
        content.Add("redirect_uri", code);

        // Get an integration
        FortnoxIntegration? integration = null;
        if(this.SiteOptions.FortnoxOptions != null  && this.SiteOptions.FortnoxOptions.ContainsKey(name)) {
            integration = this.SiteOptions.FortnoxOptions[name];
        }

        // Make sure that an integration exists
        if(integration == null) {
            fr.error = $"Aktivera integration: Det finns ingen integration med namnet {name}!";
            return fr;
        }

        try {

            // Create a request message
            HttpRequestMessage request = new HttpRequestMessage {

                Method = HttpMethod.Post,
                RequestUri = new Uri("https://apps.fortnox.se/oauth-v1/token"),
                Headers = { 
                    { "Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(integration.ClientId.GetValueOrDefault() + ":" + integration.ClientSecret.GetValueOrDefault()))}
                },
                Content = new FormUrlEncodedContent(content)
            };

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Get a response
                HttpResponseMessage response = await this.Client.SendAsync(request);

                // Check the status code for the response
                if (response.IsSuccessStatusCode == true) {

                    // Get string data
                    string? data = await response.Content.ReadAsStringAsync();

                    // Deserialize the response
                    fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                    
                    // Wait before retrying
                    await Task.Delay(this.GetDelay(r));

                    // Retry
                    continue;
                }
                else {
                    
                    // Get the error message
                    string data = await response.Content.ReadAsStringAsync();

                    // Add the error to the response
                    fr.error = $"Aktivera integration: {Regex.Unescape(data)}";
                }

                // No problems (break out from the loop)
                break;

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
            
        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Aktivera integration: {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the ActivateIntegration method

    // Refresh the integration and get credentials
    public async Task<FortnoxResponse<R>> RefreshIntegration<R>(string name, string token) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        // The body shall be sent by using the "application/x-www-form-urlencoded" format, with a character encoding of UTF-8
        IDictionary<string, string> content = new Dictionary<string, string>();
        content.Add("grant_type", "refresh_token");
        content.Add("refresh_token", token);

        // Get an integration
        FortnoxIntegration? integration = null;
        if(this.SiteOptions.FortnoxOptions != null  && this.SiteOptions.FortnoxOptions.ContainsKey(name)) {
            integration = this.SiteOptions.FortnoxOptions[name];
        }

        // Make sure that an integration exists
        if(integration == null) {
            fr.error = $"Uppdatera integration: Det finns ingen integration med namnet {name}!";
            return fr;
        }

        try {

            // Create a request message
            HttpRequestMessage request = new HttpRequestMessage {

                Method = HttpMethod.Post,
                RequestUri = new Uri("https://apps.fortnox.se/oauth-v1/token"),
                Headers = { 
                    { "Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(integration.ClientId.GetValueOrDefault() + ":" + integration.ClientSecret.GetValueOrDefault()))}
                },
                Content = new FormUrlEncodedContent(content)
            };

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Get a response
                HttpResponseMessage response = await this.Client.SendAsync(request);

                // Check the status code for the response
                if (response.IsSuccessStatusCode == true) {

                    // Get string data
                    string? data = await response.Content.ReadAsStringAsync();

                    // Deserialize the response
                    fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                    
                    // Wait before retrying
                    await Task.Delay(this.GetDelay(r));

                    // Retry
                    continue;
                }
                else {
                    
                    // Get the error message
                    string data = await response.Content.ReadAsStringAsync();

                    // Add the error to the response
                    fr.error = $"Uppdatera integration: {Regex.Unescape(data)}";
                }

                // No problems (break out from the loop)
                break;

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
            
        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Uppdatera integration: {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the RefreshIntegration method

    #endregion

    #region Add methods

    // Add a post
    public async Task<FortnoxResponse<R>> Add<R>(R root, string uri) {
        
        // Convert the post to json
        string json = JsonSerializer.Serialize<R>(root, this.JsonOptions);

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        // Send data as application/json data
        using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json")) {

            try {

                // Implement a retry pattern
                for (int r = 0; r < this.MaxRetries; r++) {

                    // Get the response
                    HttpResponseMessage response = await this.Client.PostAsync(uri, content);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);

                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                        
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else {
                        
                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Add: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;

                } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
                
            }
            catch (Exception ex) {

                // Add exception data
                fr.error = $"Add: {uri}. {ex.ToString()}";
            }
        }

        // Return the response
        return fr;

    } // End of the Add method

    #endregion

    #region Update methods

    // Update a post
    public async Task<FortnoxResponse<R>> Update<R>(R root, string uri) {

        // Convert the post to json
        string json = JsonSerializer.Serialize<R>(root, this.JsonOptions);

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        // Send data as application/json data
        using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json")) {

            try {

                // Implement a retry pattern
                for (int r = 0; r < this.MaxRetries; r++) {
                    
                    // Get the response
                    HttpResponseMessage response = await this.Client!.PutAsync(uri, content);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                            
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Update: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;

                } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

            }
            catch (Exception ex) {

                // Add exception data
                fr.error = $"Update: {uri}. {ex.ToString()}";
            }
        }

        // Return the response
        return fr;

    } // End of the Update method

    // Take an action
    public async Task<FortnoxResponse<R>> Action<R>(string uri) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Get the response
                HttpResponseMessage response = await this.Client!.PutAsync(uri, null);

                // Check the status code for the response
                if (response.IsSuccessStatusCode == true) {

                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Deserialize the data
                    fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);

                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                            
                    // Wait before retrying
                    await Task.Delay(this.GetDelay(r));

                    // Retry
                    continue;
                }
                else {

                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Add error data
                    fr.error = $"Action: {uri}. {Regex.Unescape(data)}";
                }

                // No problems (break out from the loop)
                break;

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
            
            
        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Action: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the Action method

    #endregion

    #region Get methods

    //  Get a list with posts or just a post
    public async Task<FortnoxResponse<R>> Get<R>(string uri) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Get the response
                HttpResponseMessage response = await this.Client!.GetAsync(uri);

                // Check the status code for the response
                if (response.IsSuccessStatusCode == true) {

                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Deserialize the data
                    fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                            
                    // Wait before retrying
                    await Task.Delay(this.GetDelay(r));

                    // Retry
                    continue;
                }
                else {
                    
                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Add error data
                    fr.error = $"Get: {uri}. {Regex.Unescape(data)}";
                }

                // No problems (break out from the loop)
                break;

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Get: {uri}. {ex.ToString()}";
        }

        // Return the post
        return fr;

    } // End of the Get method

    #endregion

    #region Delete methods

    // Delete a post
    public async Task<FortnoxResponse<bool>> Delete(string uri) {

        // Create the response to return
        FortnoxResponse<bool> fr = new FortnoxResponse<bool>();

        // Indicate success
        fr.model = true;

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Get the response
                HttpResponseMessage response = await this.Client!.DeleteAsync(uri);

                // Check the status code for the response
                if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                            
                    // Wait before retrying
                    await Task.Delay(this.GetDelay(r));

                    // Retry
                    continue;
                }
                else if (response.IsSuccessStatusCode == false) {

                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Add error data
                    fr.model = false;
                    fr.error = $"Delete: {uri}. {Regex.Unescape(data)}";
                }

                // No problems (break out from the loop)
                break;

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

        }
        catch (Exception ex) {

            // Add exception data
            fr.model = false;
            fr.error = $"Delete: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the Delete method

    #endregion

    #region File methods

    // Upload a file
    public async Task<FortnoxResponse<R>> UploadFile<R>(Stream stream, string file_name, string uri) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        // Send data as multipart/form-data content
        using (MultipartFormDataContent content = new MultipartFormDataContent()) {

            // Add content
            content.Add(new StreamContent(stream), "file", file_name);

            try {

                // Implement a retry pattern
                for (int r = 0; r < this.MaxRetries; r++) {

                    // Get the response
                    HttpResponseMessage response = await this.Client!.PostAsync(uri, content);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get the data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                            
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"UploadFile: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;

                } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

            }
            catch (Exception ex) {

                // Add exception data
                fr.error = $"UploadFile: {uri}. {ex.ToString()}";
            }
        }

        // Return the response
        return fr;

    } // End of the UploadFile method

    // Download a file
    public async Task<FortnoxResponse<bool>> DownloadFile(Stream stream, string uri) {

        // Create the response to return
        FortnoxResponse<bool> fr = new FortnoxResponse<bool>();

        // Indicate success
        fr.model = true;

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Get the response
                HttpResponseMessage response = await this.Client!.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);

                // Check the status code for the response
                if (response.IsSuccessStatusCode == true) {

                    // Get the stream
                    await response.Content.CopyToAsync(stream);
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                            
                    // Wait before retrying
                    await Task.Delay(this.GetDelay(r));

                    // Retry
                    continue;
                }
                else {

                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Add error data
                    fr.model = false;
                    fr.error = $"DownloadFile: {uri}. {Regex.Unescape(data)}";
                }

                // No problems (break out from the loop)
                break;

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
  
        }
        catch (Exception ex) {
            
            // Add exception data
            fr.model = false;
            fr.error = $"DownloadFile: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the DownloadFile method

    #endregion

    #region Helper methods

    // Get a delay in milliseconds
    private int GetDelay(int r) {

        return (this.BaseDelay * (int)Math.Pow(2d, (double)r)) + (this.RandomGenerator.Next(0, this.BaseDelay));

    } // End of the GetDelay method
    
    #endregion

} // End of the class