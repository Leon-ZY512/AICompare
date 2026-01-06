using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace AICompare.Hubs
{
    public class StatsHub : Hub
    {
        public async Task UpdateStats(object stats)
        {
            await Clients.All.SendAsync("ReceiveStatsUpdate", stats);
        }
    }
} 