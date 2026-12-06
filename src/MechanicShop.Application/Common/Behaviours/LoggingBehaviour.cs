using MechanicShop.Application.Common.Interfaces;
using MediatR;
using MediatR.Pipeline;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Behaviours
{
    public class LoggingBehaviour<TRequest, TResponse>(
        ILogger<TRequest> logger, IUser user, IIdentityService identityService) 
        : IRequestPreProcessor<TRequest>
    {
        private readonly ILogger<TRequest> _logger = logger;
        private readonly IUser _user = user;
        private readonly IIdentityService _identityService = identityService;

        public async Task Process(TRequest request, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var userId = _user.Id ?? string.Empty;
            string? userName = string.Empty;

            if (!string.IsNullOrEmpty(userId))
            {
                userName = await _identityService.GetUserNameAsync(userId);
            }

            _logger.LogInformation(
                "Request: {Name} {@UserId} {@UserName} {@Request}", requestName, userId, userName, request);
        }
    }
}
