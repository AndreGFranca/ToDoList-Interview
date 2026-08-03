using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.Services;

namespace ToDoList.Application.Auth
{
    public class ApiKeyAuthenticationHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IRepository<ApiKey> _apikeyRepository;
        private readonly IApiKeyService _apiKeyService;

        public ApiKeyAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            IApiKeyService apiKeyService,
            IRepository<ApiKey> apikeyRepository)
            : base(options, logger, encoder, clock)
        {
            _apikeyRepository = apikeyRepository;
            _apiKeyService = apiKeyService;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-API-Key", out var apiKey))
            {
                return AuthenticateResult.NoResult();
            }
            var apikeyhash = _apiKeyService.Hash(apiKey!);
            var register = await _apikeyRepository.Query().AsNoTracking().FirstOrDefaultAsync(k => k.KeyHash == apikeyhash);

            if (register == null || !register.IsActive)
            {
                return AuthenticateResult.Fail("API Key inválida.");
            }

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, register.CompanyId.ToString()),
            new Claim("CompanyId", register.CompanyId.ToString())
        };

            var identity = new ClaimsIdentity(
                claims,
                Scheme.Name);

            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(
                principal,
                Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
    }
}
