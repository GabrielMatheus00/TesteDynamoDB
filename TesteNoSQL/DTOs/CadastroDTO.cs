namespace TesteNoSQL.DTOs
{
    public record CadastroDTO
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
