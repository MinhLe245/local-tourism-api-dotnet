using Microsoft.AspNetCore.SignalR;

namespace LocalTourism.Api.Hubs
{
    public class PaymentHub : Hub
    {
        public async Task JoinPaymentGroup(string bookingId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, bookingId);
        }
    }
}