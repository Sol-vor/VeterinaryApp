using Microsoft.EntityFrameworkCore;
using VeterinaryApp.Data;

namespace VeterinaryApp.Services
{
    public class AppointmentNoShowService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AppointmentNoShowService> _logger;

        // Как часто проверяем и сколько ждём опоздания перед отметкой
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan GracePeriod = TimeSpan.FromMinutes(15);

        public AppointmentNoShowService(
            IServiceScopeFactory scopeFactory,
            ILogger<AppointmentNoShowService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Первый прогон при старте приложения, далее по интервалу
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await MarkNoShowsAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break; // остановка приложения
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка авто-отметки неявок");
                }

                try
                {
                    await Task.Delay(CheckInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task MarkNoShowsAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var createdId = await db.AppointmentStatuses
                .Where(s => s.AppointmentStatusName == "Создана")
                .Select(s => s.AppointmentStatusId)
                .FirstOrDefaultAsync(ct);

            var noShowId = await db.AppointmentStatuses
                .Where(s => s.AppointmentStatusName == "Неявка")
                .Select(s => s.AppointmentStatusId)
                .FirstOrDefaultAsync(ct);

            if (createdId == 0 || noShowId == 0) return;

            var threshold = DateTime.Now - GracePeriod;

            var affected = await db.Appointments
                .Where(a => a.AppointmentStatusId == createdId && a.EndDateTime < threshold)
                .ExecuteUpdateAsync(s => s.SetProperty(
                    a => a.AppointmentStatusId, noShowId), ct);

            if (affected > 0)
            {
                _logger.LogInformation("Авто-отметка неявок: {Count} записей", affected);
            }
        }
    }
}