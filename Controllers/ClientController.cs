using System.Text.Json;
using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Annytab.Fortnox.Helpers;
using Annytab.Fortnox.Services;
using Annytab.Fortnox.Models;
using Annytab.Fortnox.Options;

using Annytab.Fortnox.Client;
using Annytab.Fortnox.Client.Models;
using System.ComponentModel;
using Microsoft.Extensions.Configuration.UserSecrets;


namespace Annytab.Fortnox.Controllers;

// Customer controller
[Authorize(AuthenticationSchemes = "Client")]
public class ClientController : BaseController {

    #region Variables

    private readonly ILogger<ClientController> Logger;
    private readonly SiteOptions SiteOptions;
    private readonly ClientService ClientService;
    private readonly FortnoxService FortnoxService;
    private readonly CommonService CommonService;
    private readonly PasswordHasher<ClientModel> PasswordHasher;

    #endregion

    #region Constructors

    // Creates a new instance
    public ClientController(IRazorViewEngine view_engine, ILogger<ClientController> logger, IOptions<SiteOptions> siteOptions, 
        ClientService clientService, FortnoxService fortnoxService, CommonService commonService, PasswordHasher<ClientModel> passwordHasher) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.SiteOptions = siteOptions.Value;
        this.ClientService = clientService;
        this.FortnoxService = fortnoxService;
        this.CommonService = commonService;
        this.PasswordHasher = passwordHasher;

    } // End of the constructor

    #endregion

    #region Authentication methods

    // Get the login page
    // GET: /klient/inloggning
    [Route("/klient/inloggning")]
    [AllowAnonymous]
    public async Task<IActionResult> Login() {

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "Logga in";
        ViewBag.MetaDescription = "Här kan du logga in.";
        ViewBag.MetaKeywords = "logga in";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/klient/inloggning";
        ViewBag.CurrentPage = "klient/inloggning";

        // Return the view
        return await Task.Run(() => View("/Views/Client/Login.cshtml"));

    } // End of the Login method

    // Logga in
    // POST: /klient/inloggning
    [HttpPost]
    [Route("/klient/inloggning")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();
        string password = collection["password"].ToString();
        string integration = collection["integration"].ToString();
        string authorization_code = collection["code"].ToString();
        string redirect_uri = collection["redirect"].ToString();

        // Get a client
        ClientModel client = await this.ClientService.GetOneByEmail(email);

        // Check if the email exists and if the password is correct
        if (client != null && await this.ClientService.ValidatePassword(client, password)) {

            // Check if we should activate the integration
            if(authorization_code != "") {

                // Try to activate the integration
                FortnoxResponse<AuthorizationModel> response = await this.FortnoxService.ActivateIntegration<AuthorizationModel>(integration, authorization_code, redirect_uri);

                // Check if the response was successful
                if(response.model != null) {

                    // Update the client
                    if(client.Integration == null) {
                        client.Integration = new Dictionary<string, AuthorizationModel>() {
                            {integration, response.model}
                        };
                    }
                    else if (client.Integration.ContainsKey(integration) == false) {
                        client.Integration.Add(integration, response.model);
                    }
                    else {
                        client.Integration[integration] = response.model;
                    }
                    client.UpdatedDate = DateTime.UtcNow;
                    await this.ClientService.Update(client.Id.GetValueOrDefault(), client);
                }
                else {

                    // Return failure
                    return Json(data: new ResponseDataModel(false, response.error.GetValueOrDefault()));
                }
            }

            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity("Client");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, client.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Name, client.Email.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Role, client.Role.GetValueOrDefault()));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            // Sign in the customer
            await HttpContext.SignInAsync("Client", principal);

            // Return success
            return Json(data: new ResponseDataModel(true, $"Du har nu loggats in!", "/klient")); 
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Användarnamnet eller lösenordet är felaktigt!"));
        }

    } // End of the Login method

    // Aktivera konto
    // POST: /klient/aktivera
    [HttpPost]
    [Route("/klient/aktivera")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(IFormCollection collection) {

        // Get form data
        string integration = collection["integration"].ToString();
        string authorization_code = collection["code"].ToString();
        string redirect_uri = collection["redirect"].ToString();

        // Get signed in client
        //Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        //ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Make sure that a client is signed in
        if(client != null) {

            // Check if we should activate the integration
            if(authorization_code != "") {

                // Try to activate the integration
                FortnoxResponse<AuthorizationModel> response = await this.FortnoxService.ActivateIntegration<AuthorizationModel>(integration, authorization_code, redirect_uri);

                // Check if the response was successfull
                if(response.model != null) {

                    // Update the client
                    if(client.Integration == null) {
                        client.Integration = new Dictionary<string, AuthorizationModel>() {
                            {integration, response.model}
                        };
                    }
                    else if (client.Integration.ContainsKey(integration) == false) {
                        client.Integration.Add(integration, response.model);
                    }
                    else {
                        client.Integration[integration] = response.model;
                    }
                    client.UpdatedDate = DateTime.UtcNow;
                    await this.ClientService.Update(client.Id.GetValueOrDefault(), client);

                    // Update the claim
                    await HttpContext.SignOutAsync("Client");
                    ClaimsIdentity identity = new ClaimsIdentity("Client");
                    identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, client.Id.GetValueOrDefault()));
                    identity.AddClaim(new Claim(ClaimTypes.Name, client.Email.GetValueOrDefault()));
                    identity.AddClaim(new Claim(ClaimTypes.Role, client.Role.GetValueOrDefault()));
                    ClaimsPrincipal principal = new ClaimsPrincipal(identity);
                    await HttpContext.SignInAsync("Client", principal);

                }
                else {

                    // Return failure
                    return Json(data: new ResponseDataModel(false, response.error.GetValueOrDefault()));
                }
            }
            
            // Return success
            return Json(data: new ResponseDataModel(true, $"Din integration har aktiverats!", "/klient")); 
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Du är inte inloggad, logga in eller skapa ett nytt konto!"));
        }
        
    } // End of the Activate method

    // Create an account
    // POST: /klient/skapa
    [HttpPost]
    [Route("/klient/skapa")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> CreateAccount(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString().GetValueOrDefault();
        string password = collection["password"].ToString().GetValueOrDefault();
        string integration = collection["integration"].ToString();
        string authorization_code = collection["code"].ToString();
        string redirect_uri = collection["redirect"].ToString();

        // Get a client
        ClientModel client = await this.ClientService.GetOneByEmail(email);

        // Make sure that the client does not exist
        if(client == null) {

            // Create a new client
            client = new ClientModel();
            client.Email = email;
            client.Password = this.PasswordHasher.HashPassword(client, password);
            client.Role = "User";
            client.AddedDate = DateTime.UtcNow;
            client.UpdatedDate = client.AddedDate;

            // Add the client
            await this.ClientService.Add(client);

            // Send an email
            await this.CommonService.SendEmail(this, "info@fortnox.annytab.se", client.Email.GetValueOrDefault(), "Nytt konto - Fortnox integrationer", "Välkommen till oss<br /><br />Ett nytt konto har skapats till dig och du kan nu logga in med det lösenord som du har valt.");

            // Check if we should activate the integration
            if(authorization_code != "") {

                // Try to activate the integration
                FortnoxResponse<AuthorizationModel> response = await this.FortnoxService.ActivateIntegration<AuthorizationModel>(integration, authorization_code, redirect_uri);

                // Check if the response was successfull
                if(response.model != null) {

                    // Update the client
                    if(client.Integration == null) {
                        client.Integration = new Dictionary<string, AuthorizationModel>() {
                            {integration, response.model}
                        };
                    }
                    else if (client.Integration.ContainsKey(integration) == false) {
                        client.Integration.Add(integration, response.model);
                    }
                    else {
                        client.Integration[integration] = response.model;
                    }
                    client.UpdatedDate = DateTime.UtcNow;
                    await this.ClientService.Update(client.Id.GetValueOrDefault(), client);
                }
                else {

                    // Return failure
                    return Json(data: new ResponseDataModel(false, response.error.GetValueOrDefault()));
                }
            }

            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity("Client");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, client.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Name, client.Email.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Role, client.Role.GetValueOrDefault()));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            // Sign in the customer
            await HttpContext.SignInAsync("Client", principal);

            // Return success
            return Json(data: new ResponseDataModel(true, $"Du har nu loggats in!", "/klient")); 
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Det finns redan en registrerad klient med angiven e-post, begär ett nytt lösenord om du har glömt bort lösenordet."));
        }

    } // End of the CreateAccount method

    // Forgot password
    // POST: /klient/losenord
    [HttpPost]
    [Route("/klient/losenord")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();

        // Get a client
        ClientModel client = await this.ClientService.GetOneByEmail(email);

        // Make sure that the client exists
        if(client == null) {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Det finns ingen användare med angiven e-postadress, du kan skapa ett nytt konto om du vill."));       
        }
        else {

            // Generate a new password
            string password = this.CommonService.GenerateRandomString(new Random(), 20);
            client.Password = this.PasswordHasher.HashPassword(client, password);

            // Update the client
            await this.ClientService.Update(client.Id.GetValueOrDefault(), client);

            // Send an email
            await this.CommonService.SendEmail(this, "info@fortnox.annytab.se", client.Email.GetValueOrDefault(), "Glömt lösenord - Fortnox integrationer", "Ditt nya lösenord är: <b>" + password + "</b>. Du kan nu logga in för att välja ett nytt lösenord.");

            // Return success
            return Json(data: new ResponseDataModel(true, $"Ett nytt lösenord har skickats till din e-postadress."));
        }

    } // End of the ForgotPassword method

    // Delete a client
    // Delete: /klient/radera
    [HttpDelete]
    [Route("/klient/radera")]
    public async Task<IActionResult> Delete() {

        // Get signed in client
        //Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        //ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Make sure that a client is signed in
        if(client != null) {
            
            // Delete the client
            await this.ClientService.Delete(client.Id.GetValueOrDefault());

            // Send an email
            await this.CommonService.SendEmail(this, "info@fortnox.annytab.se", client.Email.GetValueOrDefault(), "Konto raderat - Fortnox integrationer", "Ditt konto hos fortnox.annytab.se har nu raderats, tack för din tid hos oss.");

            // Sign out the customer
            await HttpContext.SignOutAsync("Client");

            // Return success
            return Json(data: new ResponseDataModel(true, $"Ditt konto har raderats!", "/"));
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Du måste vara inloggad för att kunna ta bort ditt konto!"));
        }
        
    } // End of the delete method

    // Sign out the client
    // GET: /kund/utloggning
    [HttpGet]
    [Route("/klient/utloggning")]
    public async Task<IActionResult> Logout() {

        // Sign out the customer
        await HttpContext.SignOutAsync("Client");

        // Redirect the user to start page
        return Redirect("/");   

    } // End of the Logout method

    #endregion

    #region Get methods

    // Get the client start page
    // GET: /klient
    [HttpGet]
    [Route("/klient")]
    public async Task<IActionResult> Index() {

        // Get signed in client
        //Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        //ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "Redigera uppgifter";
        ViewBag.MetaDescription = "Här kan du redigera dina uppgifter.";
        ViewBag.MetaKeywords = "redigera, uppgifter";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/klient";
        ViewBag.CurrentPage = "klient";
        ViewBag.Client = client;

        // Return the view
        return await Task.Run(() => View("/Views/Client/Index.cshtml"));
        //return View("/Views/Client/Index.cshtml");
        

    } // End of the Index method

    // Get opencart page
    // GET: /opencart
    [HttpGet]
    [Route("/opencart")]
    [AllowAnonymous]
    public async Task<IActionResult> OpenCart() {

        // Get signed in client
        //Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        //ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Get the code parameter
        string? code = null;
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("code") == true) {
            code = ControllerContext.HttpContext.Request.Query["code"];
        }

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "OpenCart";
        ViewBag.MetaDescription = "Det här är en integration mellan OpenCart och Fortnox.";
        ViewBag.MetaKeywords = "OpenCart";
        ViewBag.MetaRobots = "index, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/opencart";
        ViewBag.CurrentPage = "klient";
        ViewBag.Client = client;
        ViewBag.Integration = "OpenCart";
        ViewBag.Code = code;
        ViewBag.Redirect = this.SiteOptions!.GeneralOptions!.BaseUrl.GetValueOrDefault() + "/opencart";
        
        // Return the view
        return await Task.Run(() => View("/Views/Client/OpenCart.cshtml"));
        //return View("/Views/Client/OpenCart.cshtml");

    } // End of the OpenCart method

    // Get private page
    // GET: /privat
    [HttpGet]
    [Route("/privat")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Private() {

        // Get signed in client
        // Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        // ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Get the code parameter
        string? code = null;
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("code") == true) {
            code = ControllerContext.HttpContext.Request.Query["code"];
        }

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "Privat";
        ViewBag.MetaDescription = "Det här är en privat integration med Fortnox.";
        ViewBag.MetaKeywords = "Privat";
        ViewBag.MetaRobots = "noindex, nofollow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/privat";
        ViewBag.CurrentPage = "klient";
        ViewBag.Client = client;
        ViewBag.Integration = "Private";
        ViewBag.Code = code;
        ViewBag.Redirect = this.SiteOptions!.GeneralOptions!.BaseUrl.GetValueOrDefault() + "/privat";
        
        // Return the view
        return await Task.Run(() => View("/Views/Client/Private.cshtml"));

    } // End of the Private method

    #endregion

    #region Post methods

    // Update a client
    // Post: /klient/uppdatera
    [HttpPost]
    [Route("/klient/uppdatera")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get signed in client
        //Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        //ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Make sure that the client not is null
        if(client is null) {

            // Redirect to start page
            return Redirect("/");   
        }

        // Validate email
        ClientModel clientOnEmail = await this.ClientService.GetOneByEmail(data["Email"].ToString());
        if (clientOnEmail != null && client.Id != clientOnEmail.Id){
            return Redirect("/klient"); 
        }

        // Update a client
        client.Email = data["Email"].ToString();
        if(data["Password"] != "") {
            client.Password = this.PasswordHasher.HashPassword(client, data["Password"].ToString());
        }
        client.UpdatedDate = DateTime.UtcNow;
        
        // Update the client
        await this.ClientService.Update(client.Id.GetValueOrDefault(), client);

        // Update the claim
        await HttpContext.SignOutAsync("Client");
        ClaimsIdentity identity = new ClaimsIdentity("Client");
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, client.Id.GetValueOrDefault()));
        identity.AddClaim(new Claim(ClaimTypes.Name, client.Email.GetValueOrDefault()));
        identity.AddClaim(new Claim(ClaimTypes.Role, client.Role.GetValueOrDefault()));
        ClaimsPrincipal principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync("Client", principal);

        // Redirect to the start page
        return Redirect("/klient");

    } // End of the Edit method

    #endregion

    #region Validation methods

    // Validate an email
    // Post: /klient/validera/epost
    [HttpPost]
    [Route("/klient/validera/epost")]
    public async Task<IActionResult> VerifyEmail(IFormCollection data) {

        // Get form data
        string id = data["id"].ToString();
        string email = data["Email"].ToString();

        // Get a client on email
        ClientModel client = await this.ClientService.GetOneByEmail(email);

        // Check if the email exists already
        if (client != null && id != client.Id)
        {
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyEmail method

    #endregion

} // End of the class