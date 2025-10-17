using System.ComponentModel.DataAnnotations;

namespace FIAP.GlobalSolution.EcoSynergy.Domain.Entities;

public class DadoSensor
{
    [Key]
    public int Id { get; set; }  
    public DateTime Timestamp { get; set; }  // Data e hora da leitura do sensor
    public double ValorLuminosidade { get; set; }  // Em lux
    public string NomeSensor { get; set; } = string.Empty;
    public int ProducaoEnergiaId { get; set; }
}