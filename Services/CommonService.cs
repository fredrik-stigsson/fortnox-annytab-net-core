using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Annytab.Fortnox.Controllers;
using Annytab.Fortnox.Models;
using Annytab.Fortnox.Options;

namespace Annytab.Fortnox.Services;

// This class handles common methods
public class CommonService {

    #region Variables

    private readonly ILogger<CommonService> Logger;
    private readonly IHttpClientFactory HttpClientFactory;
    private readonly SiteOptions SiteOptions;

    #endregion

    #region Constructors

    // Creates a new instance
    public CommonService(ILogger<CommonService> logger, IHttpClientFactory httpClientFactory, IOptions<SiteOptions> siteOptions) {

        // Set values for instance variables
        this.Logger = logger;
        this.HttpClientFactory = httpClientFactory;
        this.SiteOptions = siteOptions.Value;

    } // End of the constructor

    #endregion

    #region Generators

    // Generate a random string
    public string GenerateRandomString(Random rnd, Int32 length) {
        
        // Create the string to return
        string text = "";

        // Create an array with possible chars
        Char[] possible = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789#!+-%&=".ToCharArray();

        // Create the password
        for (int i = 0; i < length; i++)
        {
            Int32 randomNumber = rnd.Next(possible.Length);
            text += possible[randomNumber];
        }

        // Return string
        return text;

    } // End of the GenerateRandomString method

    #endregion

    #region Parsing

    // Parse a string to a valid decimal
    public decimal ParseValidDecimal(string number, decimal min = decimal.MinValue, decimal max = decimal.MaxValue) {

        // Create the decimal to return
        decimal result = 0M;

        // Try to parse to decimal
        decimal.TryParse(number.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out result);

        // Make sure the result is within boundaries
        if(result < min) {
            result = min;
        }
        if(result > max) {
            result = max;
        }

        // Return a valid decimal
        return result;

    } // End of the ParseValidDecimal method

    // Parse a string to a valid integer
    public Int32 ParseValidInteger(string number, Int32 min = Int32.MinValue, Int32 max = Int32.MaxValue) {

        // Create the decimal to return
        Int32 result = 0;

        // Try to parse to integer
        Int32.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out result);

        // Make sure the result is within boundaries
        if(result < min) {
            result = min;
        }
        if(result > max) {
            result = max;
        }

        // Return a valid integer
        return result;

    } // End of the ParseValidInteger method

    // Parse a string to a valid long value
    public decimal ParseValidLong(string number, Int64 min = Int64.MinValue, Int64 max = Int64.MaxValue) {

        // Create the decimal to return
        Int64 result = 0;

        // Try to parse to integer
        Int64.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out result);

        // Make sure the result is within boundaries
        if(result < min) {
            result = min;
        }
        if(result > max) {
            result = max;
        }

        // Return a valid long value
        return result;

    } // End of the ParseValidLong method

    // Parse a string to a valid date time value
    public DateTime ParseValidDateTime(string date) {

        // Create the variable to return
        DateTime result = DateTime.MinValue;

        // Try to parse the date
        DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);

        // Return the result
        return result;

    } // End of the ParseValidDateTime method

    #endregion

    #region Validation

    // Verify google recaptcha, returns a score from 0 to 1
    public async Task<decimal> VerifyGoogleRecaptcha(string token, string userIpAddress) {

        // Variables
        GoogleRecaptchaResponse? Result = null;

        // Create a client
        HttpClient client = this.HttpClientFactory.CreateClient("default");

        try {

            // Get a response
            HttpResponseMessage response = await client.PostAsync($"https://www.google.com/recaptcha/api/siteverify", 
                new FormUrlEncodedContent(
                    new List<KeyValuePair<string, string>> {
                        new KeyValuePair<string, string>("secret", "6Le0PuIoAAAAAItYnFE-nF9vr-DGKVc7v7yfqFem"),
                        new KeyValuePair<string, string>("response", token),
                        new KeyValuePair<string, string>("remoteip", userIpAddress)
                    }
                )
            );

            // Check the status code for the response
            if (response.IsSuccessStatusCode == true) {

                // Get string data
                string data = await response.Content.ReadAsStringAsync();

                // Deserialize the data
                Result = JsonSerializer.Deserialize<GoogleRecaptchaResponse>(data);
            }
            else {

                // Get string data
                string data = await response.Content.ReadAsStringAsync();

                // Log the error
                this.Logger.LogError($"VerifyGoogleRecaptcha (Error): {data}");

            }
        }
        catch (Exception ex) {

            // Log the exception
            this.Logger.LogError($"VerifyGoogleRecaptcha (Exception): {ex.ToString()}");
        }

        // Return success
        return Result != null ? Result.score.GetValueOrDefault(0M) : 0M;

    } // End of the VerifyGoogleRecaptcha method
    
    #endregion

    #region Message service

    // Send an email
    public async Task SendEmail(BaseController controller, string from, string to, string subject, string message, IList<Stream>? streams = null, IList<string>? fileNames = null) {
        
        // Add view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("Subject", subject);
        viewData.Add("Message", message);
        
        // Get the email body
        string body = await controller.RenderViewToString("/Views/Shared/_Email.cshtml", viewData);

        // Create an smtp client
        SmtpClient smtp = new SmtpClient(this.SiteOptions.EmailOptions!.Host.GetValueOrDefault(), this.SiteOptions.EmailOptions!.Port.GetValueOrDefault(0));
        smtp.Credentials = new NetworkCredential(this.SiteOptions.EmailOptions!.Address.GetValueOrDefault(), this.SiteOptions.EmailOptions!.Password.GetValueOrDefault());

        // Check if SSL should be used
        if (this.SiteOptions.EmailOptions!.UseSsl.GetValueOrDefault(false) == false) {
            
            smtp.EnableSsl = true;
        }

        // Try to send the email message
        try {

            // Create the mail message instance
            MailMessage mailMessage = new MailMessage(this.SiteOptions.EmailOptions!.Address.GetValueOrDefault(), to);

            // Add reply to addresses
            mailMessage.ReplyToList.Add(from);

            // Create the mail message
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;

            // Add an attachment
            if(streams != null && streams.Count > 0) {
                //mailMessage.CC.Add("info@frodling.se");

                for(int i = 0; i < streams.Count; i++) {

                    Attachment attachment = new Attachment(streams[i], new System.Net.Mime.ContentType("text/html; charset=utf-8"));
                    attachment.ContentDisposition!.FileName = fileNames != null && i < fileNames.Count ? fileNames[i] : "Dokument.html";
                    mailMessage.Attachments.Add(attachment);
                }
            }

            // Send the mail message
            await smtp.SendMailAsync(mailMessage);
        }
        catch (Exception ex) {

            // Log the exception
            this.Logger.LogError(ex, $"Send email to: {to}");
        }

    } // End of the SendEmail method

    #endregion

    #region Helpers

    // Get an icon for an integration
    public string GetIntegrationIcon(string name) {

        if(name == "OpenCart"){
            return "fa-brands fa-opencart fa-fw";
        }
        else if (name == "Private") {
            return "fa-solid fa-user-secret fa-fw";
        }
        else {
            return "fa-solid fa-circle-question fa-fw";
        }

    } // End of the GetIntegrationIcon method

    #endregion

} // End of the class