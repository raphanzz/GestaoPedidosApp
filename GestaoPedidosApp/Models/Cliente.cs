using System.ComponentModel.DataAnnotations;

namespace GestaoPedidosApp.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do cliente.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        public string? Telefone { get; set; }

        // Relacionamento 1:N com Pedidos
        public ICollection<Pedido>? Pedidos { get; set; }
    }
}