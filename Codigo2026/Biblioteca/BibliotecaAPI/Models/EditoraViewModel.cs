using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.Models
{
    public class EditoraViewModel
    {
        [Key]
        [Required(ErrorMessage = "O campo Id é obrigatório.")]
        public uint Id { get; set; }
        
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(50, ErrorMessage = "O campo Nome deve ter no máximo 50 caracteres.")]
        public string Nome { get; set; } = null!;

        [StringLength(50, ErrorMessage = "O campo Rua deve ter no máximo 50 caracteres.")]
        public string? Rua { get; set; }

        [StringLength(50, ErrorMessage = "O campo Bairro deve ter no máximo 50 caracteres.")]
        public string? Bairro { get; set; }
        
        [StringLength(50, ErrorMessage = "O campo Número deve ter no máximo 50 caracteres.")]
        public string? Numero { get; set; }

        [StringLength(8, ErrorMessage = "O campo CEP deve ter no máximo 8 caracteres.")]
        public string? Cep { get; set; }
        [StringLength(50, ErrorMessage = "O campo Cidade deve ter no máximo 50 caracteres.")]
        public string? Cidade { get; set; }
        [StringLength(2, ErrorMessage = "O campo Estado deve ter no máximo 2 caracteres.")]
        public string? Estado { get; set; }
    }
}
