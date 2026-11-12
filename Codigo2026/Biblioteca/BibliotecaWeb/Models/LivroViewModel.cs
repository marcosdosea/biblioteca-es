using Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaWeb.Models
{
    public class LivroViewModel
    {
        [Key]
        [Required(ErrorMessage = "O campo Id é obrigatório.")]
        public uint Id { get; set; }

        [Required(ErrorMessage = "O campo ISBN é obrigatório.")]
        [StringLength(13, ErrorMessage = "O campo ISBN deve ter no máximo 13 caracteres.")]
        public string Isbn { get; set; } = null!;

        [Required(ErrorMessage = "O campo Editora é obrigatório.")]
        public uint IdEditora { get; set; }

        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O campo Nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime? DataPublicacao { get; set; }

        [StringLength(1000, ErrorMessage = "O campo Resumo deve ter no máximo 1000 caracteres.")]
        public string? Resumo { get; set; }

        public byte[]? FotoCapa { get; set; }

        public IEnumerable<Autor>? Autores { get; set; }

        public SelectList? ListaEditoras { get; set; }

        public SelectList? ListaAutores { get; set; }
    }
}