using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace testtttt88;

// Keep concurrent password sign-ins for one account from updating the same
// identity concurrency stamp. Fixed slots avoid retaining submitted names.
public sealed class LocalLoginConcurrencyMiddleware(RequestDelegate next)
{
    private readonly SemaphoreSlim[] _slots = Enumerable.Range(0, 256)
        .Select(_ => new SemaphoreSlim(1, 1)).ToArray();

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        if (!HttpMethods.IsPost(request.Method) || !request.Path.Equals("/connect/token") ||
            !request.HasFormContentType)
        {
            await next(context);
            return;
        }

        var form = await request.ReadFormAsync(context.RequestAborted);
        var name = form["username"].ToString().Trim();
        if (form["grant_type"] != "password" || name.Length == 0)
        {
            await next(context);
            return;
        }

        var index = (uint)StringComparer.OrdinalIgnoreCase.GetHashCode(name) % (uint)_slots.Length;
        var slot = _slots[index];
        await slot.WaitAsync(context.RequestAborted);
        try { await next(context); }
        finally { slot.Release(); }
    }
}
