using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using testtttt88.CuaHangs;
using testtttt88.DonHangs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus;
using Volo.Abp.Security.Claims;
using Volo.Abp.Uow;

namespace testtttt88;

[Authorize]
public class OrderUpdatesHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (!Guid.TryParse(Context.User?.FindFirst(AbpClaimTypes.UserId)?.Value, out var user))
        {
            Context.Abort();
            return;
        }
        await Groups.AddToGroupAsync(Context.ConnectionId, user.ToString());
        await base.OnConnectedAsync();
    }
}

// Only invalidate the view. Each client must read the order through its own authorized API.
public class OrderUpdateHandler(
    IHubContext<OrderUpdatesHub> hub,
    IRepository<CuaHang, Guid> shops,
    IRepository<NhanVienVanChuyen, Guid> carriers,
    IUnitOfWorkManager units,
    ILogger<OrderUpdateHandler> log)
    : ILocalEventHandler<EntityChangedEventData<DonHang>>, ITransientDependency
{
    public async Task HandleEventAsync(EntityChangedEventData<DonHang> eventData)
    {
        var order = eventData.Entity;
        var users = new HashSet<string>();
        if (Guid.TryParse(order.NguoiDungId, out var buyer)) users.Add(buyer.ToString());
        if (order.ShipperId is Guid driver) users.Add(driver.ToString());
        if (order.CuaHangId != Guid.Empty && await shops.FindAsync(order.CuaHangId) is { } shop)
            users.Add(shop.ChuSoHuuId.ToString());
        if (order.Office() is Guid office && await carriers.FindAsync(office) is { DangHoatDong: true } lead)
            users.Add(lead.NguoiDungId.ToString());
        async Task Notify()
        {
            try
            {
                foreach (var user in users) await hub.Clients.Group(user).SendAsync("OrdersChanged");
            }
            catch (Exception ex) { log.LogWarning(ex, "Order update notification failed"); }
        }
        if (units.Current is { } unit) unit.OnCompleted(Notify);
        else await Notify();
    }
}
