using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SignalR;
using AICompare.Hubs;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompare.Services
{
    public class StatsBackgroundService : BackgroundService
    {
        private readonly ILogger<StatsBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _updateInterval = TimeSpan.FromSeconds(30); // Update every 30 seconds

        public StatsBackgroundService(
            ILogger<StatsBackgroundService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Statistics data background service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateStatisticsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while updating statistics data");
                }

                await Task.Delay(_updateInterval, stoppingToken);
            }

            _logger.LogInformation("Statistics data background service stopped");
        }

        private async Task UpdateStatisticsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<StatsHub>>();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Get latest statistics data
            var modelCount = await dbContext.AIModels.CountAsync();
            var comparisonCount = await dbContext.Comparisons.CountAsync();
            var userCount = await dbContext.Users.CountAsync();
            var ratingCount = await dbContext.Ratings.CountAsync();

            // Create statistics data object
            var stats = new
            {
                models = modelCount,
                comparisons = comparisonCount,
                users = userCount,
                ratings = ratingCount,
                timestamp = DateTime.Now
            };

            // Push updates to all clients via SignalR
            await hubContext.Clients.All.SendAsync("ReceiveStatsUpdate", stats);
            _logger.LogInformation("Statistics data update pushed to clients");
        }
    }
} 