using Domain.Entities;

namespace Domain.Ports
{
    public interface IPropostaRepository
    {
        Task<Proposta> Get(int id);
        Task<List<Proposta>> GetAll();
        Task<int> Insert(Proposta proposta);
        Task<int> Update(Proposta proposta);
    }
}
