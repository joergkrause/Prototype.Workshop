using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace Prototype.Workshop.Backend.Api.Security;

public sealed class ServiceBasicAuthenticationHandler : AuthenticationHandler<BasicAuthenticationSchemeOptions>
{

  private readonly IConfiguration _configuration;

  public ServiceBasicAuthenticationHandler(
    IOptionsMonitor<BasicAuthenticationSchemeOptions> options, 
    ILoggerFactory logger, 
    UrlEncoder encoder, 
    IConfiguration configuration) : base(options, logger, encoder)
  {
    _configuration = configuration;
  }

  protected override Task HandleChallengeAsync(AuthenticationProperties properties)
  {
    Response.StatusCode = StatusCodes.Status401Unauthorized;
    Response.Headers.WWWAuthenticate = "Basic realm=\"service\"";

    return Task.CompletedTask;
  }

  protected override Task<AuthenticateResult> HandleAuthenticateAsync()
  {
    var header = Request.Headers.Authorization.ToString();

    if (!AuthenticationHeaderValue.TryParse(header, out var value) || !value.Scheme.Equals(BasicSchemaDefaults.Schema, StringComparison.OrdinalIgnoreCase))
    {
      return Task.FromResult(AuthenticateResult.NoResult());
    }

    try
    {
      var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(value.Parameter ?? string.Empty));
      var seperator = decoded.IndexOf(":");
      if (seperator < 1)
      {
        return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));
      }
      var username = decoded[..seperator];
      var password = decoded[(seperator+1)..];
      var expectedUsername = _configuration["Authentication:Service:Username"];
      var expectedPassword = _configuration["Authentication:Service:Password"];

      var expectedAdminUsername = _configuration["Authentication:AdminService:Username"];
      var expectedAdminPassword = _configuration["Authentication:AdminService:Password"];


      if (expectedUsername is null || expectedPassword is null || expectedAdminPassword is null || expectedAdminUsername is null)
      {
        return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));
      }

      var userIdentity = false;
      var adminIdentity = false;

      if (CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(username), Encoding.UTF8.GetBytes(expectedUsername))
          &&
          CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(expectedPassword))) 
      {
        userIdentity = true;
      }
      if (!userIdentity)
      {
        if (CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(username), Encoding.UTF8.GetBytes(expectedAdminUsername))
          &&
          CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(expectedAdminPassword)))
        {
          adminIdentity = true;
        }
      }
      if (!userIdentity && !adminIdentity) return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));

      var identity = new ClaimsIdentity(
        [
          new Claim(ClaimTypes.Name, username),
          new Claim(ClaimTypes.NameIdentifier, userIdentity ? "allowed-service" : "allowed-admin")
        ], 
        BasicSchemaDefaults.Schema);
      var principal = new System.Security.Claims.ClaimsPrincipal(identity);
      var ticket = new AuthenticationTicket(principal, BasicSchemaDefaults.Schema);

      return Task.FromResult(AuthenticateResult.Success(ticket));
    }
    catch (FormatException fex)
    {
      return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));
    }
    catch (Exception ex)
    {
      return Task.FromResult(AuthenticateResult.Fail("Service failure"));
    }

  }


}
