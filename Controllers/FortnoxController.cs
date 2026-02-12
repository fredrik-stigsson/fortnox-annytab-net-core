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

namespace Annytab.Fortnox.Controllers;

// Customer controller
[Authorize(AuthenticationSchemes = "ClientApiAuthentication")]
public class FortnoxController : BaseController {

    #region Variables

    private readonly ILogger<FortnoxController> Logger;
    private readonly SiteOptions SiteOptions;
    private readonly ClientService ClientService;
    private readonly FortnoxService FortnoxService;
    private readonly CommonService CommonService;

    #endregion

    #region Constructors

    // Creates a new instance
    public FortnoxController(IRazorViewEngine view_engine, ILogger<FortnoxController> logger, IOptions<SiteOptions> siteOptions, 
        ClientService clientService, FortnoxService fortnoxService, CommonService commonService) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.SiteOptions = siteOptions.Value;
        this.ClientService = clientService;
        this.FortnoxService = fortnoxService;
        this.CommonService = commonService;

    } // End of the constructor

    #endregion

    #region Methods

    // Refresh tokens
    // GET: /fortnox/tokens/{name}
    [Route("/fortnox/tokens/{name}")]
    public async Task<IActionResult> RefreshTokens(string name = "") {

        // Status: 401
        // Unauthorized

        // Get signed in client
        //Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Client")!;
        //ClientModel? client = claim != null ? JsonSerializer.Deserialize<ClientModel>(claim.Value) : null;
        string clientId = this.User.FindFirstValue(ClaimTypes.NameIdentifier).GetValueOrDefault();
        ClientModel? client = await this.ClientService.GetOneById(clientId);

        // Make sure that a client exits
        if(client == null) {
            return StatusCode(403, "Du är inte autentiserad!");
        }

        // Get the integration
        FortnoxIntegration? integration = null;
        if(this.SiteOptions.FortnoxOptions != null) {

            if(client.Role == "Administrator" && this.SiteOptions.FortnoxOptions.ContainsKey("Private")) {
                integration = this.SiteOptions.FortnoxOptions["Private"];
            }
            else if (this.SiteOptions.FortnoxOptions.ContainsKey(name)){
                integration = this.SiteOptions.FortnoxOptions[name];
            }     
        }

        // Make sure that an integration exists
        if(integration == null) {
             return StatusCode(400, $"Det finns ingen integration med namnet {name}!");
        }

        // Get client integration
        AuthorizationModel? ClientIntegration = null;
        if(client.Integration != null) {
            
            if(client.Role == "Administrator" && client.Integration.ContainsKey("Private")) {
                ClientIntegration = client.Integration["Private"];
            }
            else if (client.Integration.ContainsKey(name)) {
                ClientIntegration = client.Integration[name];
            }
        }

        // Make sure that an integration exists
        if(ClientIntegration == null) {
             return StatusCode(400, $"Klienten har inte aktiverat någon integration med namnet: {name}!");
        }

        // Try to refresh tokens
        string identifier = client.Role == "Administrator" ? "Private" : name;
        FortnoxResponse<AuthorizationModel> fr = await this.FortnoxService.RefreshIntegration<AuthorizationModel>(identifier, ClientIntegration.RefreshToken.GetValueOrDefault());
        
        // Check if the response was successful
        if(fr.model != null) {

            // Update the client
            if(client.Integration == null) {
                client.Integration = new Dictionary<string, AuthorizationModel>() {
                    {identifier, fr.model}
                };
            }
            else if (client.Integration.ContainsKey(identifier) == false) {
                client.Integration.Add(identifier, fr.model);
            }
            else {
                client.Integration[identifier] = fr.model;
            }
            client.UpdatedDate = DateTime.UtcNow;
            await this.ClientService.Update(client.Id.GetValueOrDefault(), client);
        }
        else {

            // Return failure
            return StatusCode(500, fr.error);
        }

        // Return a status code and a fortnox response
        return Ok(fr);

    } // End of the RefreshTokens method

    #endregion

} // End of the class