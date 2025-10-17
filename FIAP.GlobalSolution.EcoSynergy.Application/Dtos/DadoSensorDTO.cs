using FIAP.GlobalSolution.EcoSynergy.Domain.Entities;
using FIAP.GlobalSolution.EcoSynergy.Domain.Interfaces.Dtos;
using FluentValidation;

namespace FIAP.GlobalSolution.EcoSynergy.Application.Dtos;

public class DadoSensorDTO : IDadoSensorDTO
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public double ValorLuminosidade { get; set; }
    public string NomeSensor { get; set; } = string.Empty;

    public void Validate()
    {
        var validateResult = new DadoSensorValidation().Validate(this);

        if (validateResult.IsValid)
            throw new Exception(string.Join(" e ", validateResult.Errors.Select(x => x.ErrorMessage)));
    }

    internal class DadoSensorValidation : AbstractValidator<DadoSensorDTO>
    {
        public DadoSensorValidation()
        {
            RuleFor(x => x.NomeSensor)
                .MinimumLength(5).WithMessage($"o Campo {nameof(DadoSensorDTO.NomeSensor)} deve ter no mínimo 3 caracteres.")
                .NotEmpty().WithMessage($"o Campo {nameof(DadoSensorDTO.NomeSensor)} não pode ser vazio.");

            RuleFor(x => x.ValorLuminosidade)
                .GreaterThan(0).WithMessage($"o Campo {nameof(DadoSensorDTO.ValorLuminosidade)} deve ter ser maior do que 0.");
        }
    }
}

internal static class DadoSensorMapper
{
    public static IDadoSensorDTO ToDto(this DadoSensor entity)
    {
        return new DadoSensorDTO
        {
            Id = entity.Id,
            NomeSensor = entity.NomeSensor,
            ValorLuminosidade = entity.ValorLuminosidade,
            Timestamp = entity.Timestamp
        };
    }

    public static DadoSensor ToEntity(this IDadoSensorDTO dto)
    {
        return new DadoSensor
        {
            Id = dto.Id,
            NomeSensor = dto.NomeSensor,
            ValorLuminosidade = dto.ValorLuminosidade,
            Timestamp = dto.Timestamp
        };
    }
}
