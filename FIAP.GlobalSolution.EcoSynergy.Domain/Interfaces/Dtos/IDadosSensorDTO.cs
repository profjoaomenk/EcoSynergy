namespace FIAP.GlobalSolution.EcoSynergy.Domain.Interfaces.Dtos;

public interface IDadoSensorDTO
{
    int Id { get; set; }
    DateTime Timestamp { get; set; }  
    double ValorLuminosidade { get; set; }
    string NomeSensor { get; set; }
}
