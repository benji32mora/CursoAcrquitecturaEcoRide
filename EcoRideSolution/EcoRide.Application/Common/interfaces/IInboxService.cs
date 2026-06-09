using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Application.Common.interfaces
{
    public interface IInboxService
    {
        Task<bool> HasBeenProcessedAsync(Guid messageId, CancellationToken cancellation = default);
    }
}
