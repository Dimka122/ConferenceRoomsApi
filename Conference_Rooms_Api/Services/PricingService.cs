using Conference_Rooms_Api.Domain;
using Conference_Rooms_Api.DTOs;

namespace Conference_Rooms_Api.Services
{
    /// <summary>Тарифный коэффициент для диапазона часов суток.</summary>
    public record TariffRule(int FromHour, int ToHour, decimal Multiplier, string Label);

    public interface IPricingService
    {
        CostBreakdown Calculate(Room room, BookingPeriod period, List<RoomService> selectedServices);
    }

    public class PricingService : IPricingService
    {
        // Пиковые часы объявлены первыми и имеют приоритет над стандартными.
        // Добавление нового тарифа = добавление одной строки (OCP).
        private static readonly List<TariffRule> Rules = new()
    {
        new(12, 14, 1.15m, "пиковые часы (+15%)"),
        new(18, 23, 0.80m, "вечерние часы (-20%)"),
        new(6,  9,  0.90m, "утренние часы (-10%)"),
        new(9,  12, 1.00m, "стандартные часы"),
        new(14, 18, 1.00m, "стандартные часы"),
        new(23, 24, 1.00m, "ночные часы"),
        new(0,  6,  1.00m, "ночные часы"),
    };

        public CostBreakdown Calculate(Room room, BookingPeriod period, List<RoomService> selectedServices)
        {
            var details = new List<string>();
            decimal roomCost = 0;

            var hour = period.StartsAtUtc;
            while (hour < period.EndsAtUtc)
            {
                var rule = Rules.First(r => hour.Hour >= r.FromHour && hour.Hour < r.ToHour);
                roomCost += room.BaseHourlyRate * rule.Multiplier;
                details.Add($"{hour:HH:00} — {rule.Label}");
                hour = hour.AddHours(1);
            }

            var servicesCost = selectedServices.Sum(s => s.Price);

            return new CostBreakdown(
                decimal.Round(roomCost, 2),
                servicesCost,
                decimal.Round(roomCost + servicesCost, 2),
                string.Join("; ", details.Distinct()));
        }
    }
}