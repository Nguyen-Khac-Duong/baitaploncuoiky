using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using testtttt88.DonHangs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;

namespace testtttt88.EntityFrameworkCore;

public sealed class OrderPostingLock(IDbContextProvider<testtttt88DbContext> provider)
    : IOrderPostingLock, ITransientDependency
{
    public async Task AcquireAsync(Guid orderId)
    {
        var db = await provider.GetDbContextAsync();
        if (!db.Database.IsSqlServer()) return;
        // The enclosing transactional ABP unit of work keeps this lock through commit.
        if (db.Database.CurrentTransaction == null)
            throw new InvalidOperationException("Ghi sổ cần giao dịch cơ sở dữ liệu.");
        await db.DonHangs.FromSqlInterpolated(
            $"SELECT * FROM [AppDonHangs] WITH (UPDLOCK) WHERE [Id] = {orderId}")
            .AsNoTracking().Select(x => x.Id).ToListAsync();
    }
}
