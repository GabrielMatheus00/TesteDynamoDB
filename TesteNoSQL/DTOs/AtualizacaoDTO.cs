namespace TesteNoSQL.DTOs
{
    public record AtualizacaoDTO
    {
        public string? Nome { get; set; }
        public int? Idade { get; set; }
        public string? Email { get; set; }
        public Guid Id { get; set; }
    }
}
