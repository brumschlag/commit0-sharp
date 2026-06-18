using System;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Convert = System.Convert;

namespace MediatR.Licensing;
internal class LicenseAccessor
{
    private readonly MediatRServiceConfiguration? _configuration;
    private readonly ILogger _logger;
    public LicenseAccessor(MediatRServiceConfiguration configuration, ILoggerFactory loggerFactory)
    {
        throw new System.NotImplementedException();
    }

    public LicenseAccessor(ILoggerFactory loggerFactory)
    {
        throw new System.NotImplementedException();
    }

    private License? _license;
    private readonly object _lock = new();
    public License Current => _license ??= Initialize();

    private License Initialize()
    {
        throw new System.NotImplementedException();
    }

    private Claim[] ValidateKey(string licenseKey)
    {
        throw new System.NotImplementedException();
    }
}