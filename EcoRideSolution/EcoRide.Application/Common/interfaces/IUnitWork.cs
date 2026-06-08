using System;
using System.Collections.Generic;
using System.Text;

namespace EcoRide.Application.Common.interfaces
{
    public interface IUnitWork
    {
        Task<int> SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
