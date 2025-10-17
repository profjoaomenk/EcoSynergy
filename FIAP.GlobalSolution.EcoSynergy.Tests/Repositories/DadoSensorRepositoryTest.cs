using FIAP.GlobalSolution.EcoSynergy.Domain.Entities;
using FIAP.GlobalSolution.EcoSynergy.Infra.Data;
using FIAP.GlobalSolution.EcoSynergy.Infra.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FIAP.GlobalSolution.EcoSynergy.Tests.Repositories;

public class DadoSensorRepositoryTest
{
    private readonly DbContextOptions<DataContext> _options;
    private readonly DataContext _context;
    private readonly DadoSensorRepository _repository;

    public DadoSensorRepositoryTest()
    {
        _options = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;

        _context = new DataContext(_options);
        _repository = new DadoSensorRepository(_context);
    }

    [Fact]
    public void Adicionar_DeveAdicionarClienteERetornarDadoSensor()
    {
        // Arrange
        var sensor = new DadoSensor { Id = 10, NomeSensor = "Sensor 1", ValorLuminosidade = 24.0, Timestamp = DateTime.UtcNow };

        // Act
        var resultado = _repository.Inserir(sensor);

        // Assert
        var sensorNoDb = _context.DadosSensor.FirstOrDefault(c => c.Id == sensor.Id);
        Assert.NotNull(sensorNoDb);
        Assert.Equal(sensor.Id, sensorNoDb.Id);
        Assert.Equal(sensor.NomeSensor, sensorNoDb.NomeSensor);
    }

    [Fact]
    public void Editar_DeveAtualizarSensorERetornarDadoSensor_QuandoSensorExiste()
    {
        // Arrange
        var sensor = new DadoSensor { Id = 21, NomeSensor = "Sensor 1", ValorLuminosidade = 24.0, Timestamp = DateTime.UtcNow };

        _context.DadosSensor.Add(sensor);
        _context.SaveChanges();

        sensor.NomeSensor = "Sensor Atualizado";

        // Act
        var resultado = _repository.Atualizar(sensor.Id, sensor);

        // Assert
        var sensorNoDb = _context.DadosSensor.FirstOrDefault(c => c.Id == sensor.Id);
        Assert.NotNull(sensorNoDb);
        Assert.Equal("Sensor Atualizado", sensorNoDb.NomeSensor);
    }

    [Fact]
    public void ObterPorId_DeveRetornarDadoSensor_QuandoClienteExiste()
    {
        // Arrange
        var sensor = new DadoSensor { Id = 31, NomeSensor = "Sensor 1", ValorLuminosidade = 24.0, Timestamp = DateTime.UtcNow };
        _context.DadosSensor.Add(sensor);
        _context.SaveChanges();

        // Act
        var resultado = _repository.ObterPorId(sensor.Id);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(sensor.Id, resultado.Id);
        Assert.Equal(sensor.NomeSensor, resultado.NomeSensor);
    }

    [Fact]
    public void ObterTodos_DeveRetornarListaDeClientes_QuandoExistiremClientes()
    {
        _context.DadosSensor.RemoveRange(_context.DadosSensor.ToList());
        // Arrange
        var sensores = new List<DadoSensor>
        {
            new DadoSensor { Id = 212, NomeSensor = "Sensor 1", ValorLuminosidade = 24.0, Timestamp = DateTime.UtcNow },
            new DadoSensor { Id = 311, NomeSensor = "Sensor 2", ValorLuminosidade = 14.0, Timestamp = DateTime.UtcNow.AddDays(-1) }
        };
        _context.DadosSensor.AddRange(sensores);
        _context.SaveChanges();

        // Act
        var resultado = _repository.ObterTodos();

        // Assert
        Assert.Equal(sensores.Count, resultado.Count());
        Assert.Equal(sensores[0].NomeSensor, resultado.First().NomeSensor);
        Assert.Equal(sensores[1].NomeSensor, resultado.Last().NomeSensor);
    }

    [Fact]
    public void Remover_DeveRemoverClienteERetornarDadoSensor_QuandoClienteExiste()
    {
        // Arrange
        var sensor = new DadoSensor { Id = 3211, NomeSensor = "Sensor 1", ValorLuminosidade = 24.0, Timestamp = DateTime.UtcNow };
        _context.DadosSensor.Add(sensor);
        _context.SaveChanges();

        // Act
        var resultado = _repository.Deletar(sensor.Id);

        // Assert
        var sensorNoDb = _context.DadosSensor.FirstOrDefault(c => c.Id == sensor.Id);

        Assert.Null(sensorNoDb);
        Assert.True(resultado);
    }
}


