using System.Text;
using System.Text.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Annytab.Fortnox.Services;
using Annytab.Fortnox.Models;
using Microsoft.AspNetCore.Http.Features;

namespace Annytab.Fortnox.Middleware;

public class ClientBasicAuthenticationMiddleware : AuthenticationHandler<AuthenticationSchemeOptions> {
    
    #region Variables

    private readonly ClientService ClientService;
    private string? FailReason = null;

    #endregion

    #region Constructors

    // Creates an instance
    public ClientBasicAuthenticationMiddleware(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
        UrlEncoder encoder, ClientService clientService)
        : base(options, logger, encoder) {

        this.ClientService = clientService;

    } // End of the constructor

    #endregion

    #region Methods

    // Handle autentication
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync() {
        
        // Make sure that there is an Authorization header
        if (Request.Headers.ContainsKey("Authorization") == false) {
            this.FailReason = "Auktoriseringshuvud (Authorization: Basic mekalfkj) saknas i din begäran";
            return await Task.FromResult(AuthenticateResult.Fail(this.FailReason));
        }

        // Get the authorization header
        string authHeader = Request.Headers["Authorization"].ToString().GetValueOrDefault();

        // Get email and password from token
        string authToken = authHeader.Substring("Basic ".Length).Trim();
        string decodedToken = Encoding.UTF8.GetString(Convert.FromBase64String(authToken));
        Int32 seperatorIndex = decodedToken.IndexOf(":");
        string email = decodedToken.Substring(0, seperatorIndex);
        string password = decodedToken.Substring(seperatorIndex + 1);

        // Get a client
        ClientModel client = await this.ClientService.GetOneByEmail(email);

        // Validate the password
        if (client != null && await this.ClientService.ValidatePassword(client, password))
        {
            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity(Scheme.Name);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, client.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Name, client.Email.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Role, client.Role.GetValueOrDefault()));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);
            AuthenticationTicket ticket = new AuthenticationTicket(principal, Scheme.Name);

            // Return success
            return await Task.FromResult(AuthenticateResult.Success(ticket));
        }
        else {

            // Return failure
            this.FailReason = "Felaktigt användarnamn eller lösenord";
            return await Task.FromResult(AuthenticateResult.Fail(this.FailReason));
        }

    } // End of the HandleAuthenticateAsync method

    // Return an error message
    protected override Task HandleChallengeAsync(AuthenticationProperties properties) {

        // Set the status code
        Response.StatusCode = 401;

        if (this.FailReason != null) {
            Response.ContentType = "text/plain";
            Response.WriteAsync(this.FailReason);
        }

        return Task.CompletedTask;

    } // End of the HandleChallengeAsync method

    #endregion

} // End of the class