using Domain.Enums;

namespace Domain.Entities
{
    public class Proposta
    {
        public int Id { get; set; }
        public string NomeCliente { get; set; }
        public string EnderecoCliente { get; set; }
        public string Cobertura { get; set; }
        public StatusProposta Status { get; set; }
    }
}
