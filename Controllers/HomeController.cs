using System.Text.Json;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Fortnox.Services;
using Annytab.Fortnox.Models;
using Annytab.Fortnox.Options;

namespace Annytab.Fortnox.Controllers;

// Home controller
[Authorize(AuthenticationSchemes = "Client")]
public class HomeController : BaseController {

    #region Variables

    private readonly ILogger<HomeController> Logger;
    private readonly SiteOptions SiteOptions;
    private readonly ClientService ClientService;
    private readonly CommonService CommonService;
    private readonly IWebHostEnvironment HostingEnvironment;

    #endregion

    #region Constructors

    // Creates a new instance
    public HomeController(IRazorViewEngine view_engine, ILogger<HomeController> logger, IOptions<SiteOptions> siteOptions, ClientService clientService, CommonService commonService, 
        IWebHostEnvironment hostingEnvironment) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.SiteOptions = siteOptions.Value;
        this.ClientService = clientService;
        this.CommonService = commonService;
        this.HostingEnvironment = hostingEnvironment;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the index page
    // GET: /
    [Route("/")]
    [AllowAnonymous]
    public async Task<IActionResult> Index() {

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
        ViewBag.Title = "Fortnox - integration, koppling och automatisering";
        ViewBag.MetaDescription = "Vi utvecklar integrationer mellan Fortnox och andra system, främst när det gäller e-handelssystem såsom OpenCart.";
        ViewBag.MetaKeywords = "fortnox integration";
        ViewBag.MetaRobots = "index, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se";
        ViewBag.CurrentPage = "startsidan";
        
        // Add data to the index view
        ViewBag.Client = client;
        ViewBag.Code = code;
        ViewBag.CurrentCulture = new CultureInfo(this.SiteOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
        
        // Return the view
        return await Task.Run(() => View("/Views/Home/Index.cshtml"));
        //return View();

    } // End of the Index method

    // Get the privacy page
    // GET: /integritetspolicy
    [Route("/integritetspolicy")]
    [AllowAnonymous]
    public async Task<IActionResult> Privacy() {

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "Integritetspolicy";
        ViewBag.MetaDescription = "Denna integritetspolicy beskriver de personuppgifter som vi samlar in, hur personuppgifterna samlas in, hur personuppgifterna används och dina rättigheter till dina personuppgifter.";
        ViewBag.MetaKeywords = "integritetspolicy, sekretesspolicy, integritet, sekretess";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/integritetspolicy";
        ViewBag.CurrentPage = "integritetspolicy";

        // Return the view
        return await Task.Run(() => View("/Views/Home/Privacy.cshtml"));
        //return View("/Views/Home/Privacy.cshtml");

    } // End of the Privacy method

    // Get the about us page
    // GET: /om
    [Route("/om")]
    [AllowAnonymous]
    public async Task<IActionResult> AboutUs() {

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "Om oss";
        ViewBag.MetaDescription = "Jag (Fredrik Stigsson) som driver den här hemsidan är genuint intresserad av programmering och att skapa fantastiska systemlösningar.";
        ViewBag.MetaKeywords = "om oss";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/om";
        ViewBag.CurrentPage = "om-oss";

        // Return the view
        return await Task.Run(() => View("/Views/Home/AboutUs.cshtml"));
        //return View("/Views/Home/AboutUs.cshtml");

    } // End of the AboutUs method

    // Get the contact us page
    // GET: /kontakt
    [Route("/kontakt")]
    [AllowAnonymous]
    public async Task<IActionResult> ContactUs() {

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "Kontakta oss";
        ViewBag.MetaDescription = "Ni kan kontakta oss genom att använda nedanstående kontaktformulär.";
        ViewBag.MetaKeywords = "kontakta oss";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/kontakt";
        ViewBag.CurrentPage = "kontakta-oss";

        // Return the view
        return await Task.Run(() => View("/Views/Home/ContactUs.cshtml"));
        //return View("/Views/Home/ContactUs.cshtml");

    } // End of the ContactUs method

    // Get fortnox agreement 
    // GET: /fortnox-avtal
    [Route("/fortnox-avtal")]
    [AllowAnonymous]
    public async Task<IActionResult> FortnoxAgreement() {

        // Add data to the layout view
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.Title = "ANVÄNDARAVTAL";
        ViewBag.MetaDescription = "Detta Avtal reglerar förhållandet mellan Fortnox kunder (“Slutanvändaren”) och Fortnox App-Partner (“App-utvecklaren”), från vilken Slutanvändaren har förvärvat nyttjanderätten till Licenserade Applikationer (“App”) genom Fortnox App-market.";
        ViewBag.MetaKeywords = "användaravtal";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://fortnox.annytab.se/fortnox-avtal";
        ViewBag.CurrentPage = "fortnox-avtal";

        // Return the view
        return await Task.Run(() => View("/Views/Home/FortnoxAgreement.cshtml"));

    } // End of the FortnoxAgreement method

    // Get the error page
    // GET: /fel/404
    [HttpGet]
    [Route("/fel/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Error(string id = "") {
        
        // Set common data
        ViewBag.SiteOptions = this.SiteOptions;
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.CurrentPage = "fel";
        
        // Set page data
        if(id == "404") {

            // 404: Page not found 401
            ViewBag.Title = "Sidan hittades inte (404)";
            ViewBag.Body = "Sidan som du försökte nå kunde inte hittas. Kan vara så att sidan inte finns ännu.";
            ViewBag.MetaDescription = "Sidan som du försökte nå kunde inte hittas.";
            ViewBag.MetaKeywords = "sidan hittades inte, 404";
            ViewBag.MetaCanonical = "https://fortnox.annytab.se/fel/404";
        }
        else if (id == "401") {

            // 401: Unauthorized
            ViewBag.Title = "Inte auktoriserad (401)";
            ViewBag.Body = "Du har inte behörighet att besöka den här sidan.";
            ViewBag.MetaDescription = "Du har inte behörighet att besöka den här sidan.";
            ViewBag.MetaKeywords = "inte auktoriserad, obehörig, 401";
            ViewBag.MetaCanonical = "https://fortnox.annytab.se/fel/401";
        }
        else {

            // 500: Internal Server Error
            ViewBag.Title = "Serverfel (500)";
            ViewBag.Body = "Vi har ett eller flera problem på vår server.";
            ViewBag.MetaDescription = "Vi har ett eller flera problem på vår server.";
            ViewBag.MetaKeywords = "serverfel, 500";
            ViewBag.MetaCanonical = "https://fortnox.annytab.se/fel/500";
        }

        // Return the view
        return await Task.Run(() => View("/Views/Home/Error.cshtml"));
        //return View("/Views/Home/Error.cshtml");

    } // End of the Error method

    #endregion

    #region Post methods

    // Contact us
    // POST: /kontakt
    [HttpPost]
    [Route("/kontakt")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactUs(IFormCollection collection) {

        // Get recaptcha token
        string token = collection["g-recaptcha-response"].ToString();

        // Verify Recaptcha
        System.Net.IPAddress remoteIpAddress = this.HttpContext!.Connection!.RemoteIpAddress!;
        if(await this.CommonService.VerifyGoogleRecaptcha(token, remoteIpAddress.ToString()) < 0.5M) {
            return Json(data: new ResponseDataModel(false, "Du kunde inte verfieras med recaptcha!"));
        }
        
        // Get the form data
        string from = collection["email"].ToString();
        string subject = collection["subject"].ToString();
        string message = collection["message"].ToString();

        // Transform subject and message
        //subject = System.Web.HttpUtility.HtmlEncode(subject);
        message = System.Web.HttpUtility.HtmlEncode(message);
        message = message.Replace(Environment.NewLine, "<br />");

        // Send an email
        await this.CommonService.SendEmail(this, from, "info@fortnox.annytab.se", subject + " - Fortnox integrationer", message);

        // Return a success response
        return Json(data: new ResponseDataModel(true, "Tack för att du har kontaktat oss!"));

    } // End of the ContactUs method

    #endregion

} // End of the class