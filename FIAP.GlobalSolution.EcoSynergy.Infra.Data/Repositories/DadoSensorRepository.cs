using FIAP.GlobalSolution.EcoSynergy.Domain.Entities;
using FIAP.GlobalSolution.EcoSynergy.Domain.Interfaces;

namespace FIAP.GlobalSolution.EcoSynergy.Infra.Data.Repositories;

public class DadoSensorRepository : IDadoSensorRepository
{
    private readonly DataContext _context;

    public DadoSensorRepository(DataContext context)
    {
        _context = context;
    }

    public bool Atualizar(int id, DadoSensor entity)
    {
        var dadoSensor = _context.DadosSensor.Find(id);

        if (dadoSensor is null)
        {
            return false;
        }

        dadoSensor.NomeSensor = entity.NomeSensor;
        dadoSensor.ValorLuminosidade = entity.ValorLuminosidade;
        dadoSensor.Timestamp = entity.Timestamp;

        _context.DadosSensor.Update(entity);
        var result = _context.SaveChanges();
        return result > 0;
    }

    public bool Deletar(int id)
    {
        var entity = _context.DadosSensor.Find(id);
        
        if(entity is null)
        {
            return false;
        }
        _context.DadosSensor.Remove(entity);
        var result = _context.SaveChanges();
        return result > 0;
    }

    public bool Inserir(DadoSensor entity)
    {
        _context.DadosSensor.Add(entity);
        var result = _context.SaveChanges();
        return result > 0;
    }

    public DadoSensor? ObterPorId(int id)
    {
        return _context.DadosSensor.Find(id);
    }

    public IEnumerable<DadoSensor> ObterTodos()
    {
        return _context.DadosSensor.ToList();
    }
}
