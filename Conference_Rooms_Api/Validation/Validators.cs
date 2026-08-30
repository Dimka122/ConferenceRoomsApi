using Conference_Rooms_Api.DTOs;
using FluentValidation;

namespace Conference_Rooms_Api.Validation;

public class CreateRoomRequestValidator : AbstractValidator<CreateRoomRequest>
{
    public CreateRoomRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100)
            .WithMessage("Название зала обязательно, максимум 100 символов.");
        RuleFor(x => x.Capacity).GreaterThan(0)
            .WithMessage("Вместимость должна быть больше 0.");
        RuleFor(x => x.BaseHourlyRate).GreaterThan(0)
            .WithMessage("Стоимость аренды должна быть больше 0.");
        RuleForEach(x => x.Services).ChildRules(s =>
        {
            s.RuleFor(i => i.Name).NotEmpty().MaximumLength(100);
            s.RuleFor(i => i.Price).GreaterThan(0);
        });
    }
}

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.RoomId).NotEmpty().WithMessage("Не указан зал.");
        RuleFor(x => x.DurationHours).InclusiveBetween(1, 24)
            .WithMessage("Продолжительность — от 1 до 24 часов.");
        RuleFor(x => x.StartsAt).GreaterThan(DateTime.UtcNow)
            .WithMessage("Нельзя бронировать в прошлом.");
    }
}

