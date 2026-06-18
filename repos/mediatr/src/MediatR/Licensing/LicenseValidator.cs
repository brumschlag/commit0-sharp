using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace MediatR.Licensing;
internal class LicenseValidator
{
    private readonly ILogger _logger;
    private readonly DateTimeOffset? _buildDate;
    public LicenseValidator(ILoggerFactory loggerFactory) : this(loggerFactory, BuildInfo.BuildDate)
    {
        throw new System.NotImplementedException();
    }

    public LicenseValidator(ILoggerFactory loggerFactory, DateTimeOffset? buildDate)
    {
        throw new System.NotImplementedException();
    }

    public void Validate(License license)
    {
        throw new System.NotImplementedException();
    }
}