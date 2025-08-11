using Domain.Ports;

namespace Data.Proposta
{
    public class PropostaRepository : IPropostaRepository
    {
        private DbContext _dbContext;
        public PropostaRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Domain.Entities.Proposta> Get(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Domain.Entities.Proposta>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<int> Insert(Domain.Entities.Proposta proposta)
        {
            _dbContext.Propostas.Add(proposta);
            await _dbContext.SaveChangesAsync();
            return proposta.Id;
        }

        public Task<int> Update(Domain.Entities.Proposta proposta)
        {
            throw new NotImplementedException();
        }
    }
}
