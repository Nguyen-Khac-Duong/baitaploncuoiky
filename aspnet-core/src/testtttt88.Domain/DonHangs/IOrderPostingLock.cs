using System;
using System.Threading.Tasks;

namespace testtttt88.DonHangs;

public interface IOrderPostingLock
{
    Task AcquireAsync(Guid orderId);
}
