using FIAP.GlobalSolution.EcoSynergy.Application.Dtos;
using FIAP.GlobalSolution.EcoSynergy.Application.Interfaces;
using FIAP.GlobalSolution.EcoSynergy.Domain.Interfaces;
using FIAP.GlobalSolution.EcoSynergy.Domain.Interfaces.Dtos;

namespace FIAP.GlobalSolution.EcoSynergy.Application.Services;

public class DadoSensorService : IDadoSensorService
{
    private readonly IDadoSensorRepository _repository;

    public DadoSensorService(IDadoSensorRepository repository)
    {
        _repository = repository;
    }

    public bool Atualizar(int id, IDadoSensorDTO entity)
    {
        return _repository.Atualizar(id, entity.ToEntity());
    }

    public bool Deletar(int id)
    {
        return _repository.Deletar(id);
    }

    public bool Inserir(IDadoSensorDTO entity)
    {
        return _repository.Inserir(entity.ToEntity());
    }

    public IDadoSensorDTO? ObterPorId(int id)
    {
        return _repository.ObterPorId(id)?.ToDto();  
    }

    public IEnumerable<IDadoSensorDTO> ObterTodos()
    {
        return _repository.ObterTodos().Select(x => x.ToDto());
    }
}
