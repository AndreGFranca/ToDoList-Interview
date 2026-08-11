using DocumentFormat.OpenXml.Office2016.Excel;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom.Cache;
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
        private readonly IRedisCacheService _redisCacheService;
        private readonly TimeSpan ttl = new TimeSpan(hours: 1, minutes: 0, seconds: 0);

        public ApiKeyAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            IApiKeyService apiKeyService,
            IRepository<ApiKey> apikeyRepository,
            IRedisCacheService redisCacheService)
            : base(options, logger, encoder, clock)
        {
            _apikeyRepository = apikeyRepository;
            _apiKeyService = apiKeyService;
            _redisCacheService = redisCacheService;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-API-Key", out var apiKey))
            {
                return AuthenticateResult.NoResult();
            }
            var apikeyhash = _apiKeyService.Hash(apiKey!);
            //var version = await _redisCacheService.GetAsync<long>(RedisKeys.CompanyVersion(_currentCompany.CompanyId));
            var cache = await _redisCacheService.GetAsync<int>(RedisKeys.ApiKey(apikeyhash));
            if (cache == 0)
            {

                var register = await _apikeyRepository.Query().AsNoTracking().FirstOrDefaultAsync(k => k.KeyHash == apikeyhash);

                if (register == null || !register.IsActive)
                {
                    return AuthenticateResult.Fail("API Key inválida.");
                }
                await _redisCacheService.SetAsync(RedisKeys.ApiKey(apikeyhash), register.CompanyId, ttl);
                cache = await _redisCacheService.GetAsync<int>(RedisKeys.ApiKey(apikeyhash));
            }

            //var register = await _apikeyRepository.Query().AsNoTracking().FirstOrDefaultAsync(k => k.KeyHash == apikeyhash);

            //if (register == null || !register.IsActive)
            //{
            //    return AuthenticateResult.Fail("API Key inválida.");
            //}

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, cache.ToString()),
                new Claim("CompanyId", cache.ToString())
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
