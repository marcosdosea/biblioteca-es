using System;
using System.Collections.Generic;
using System.Text;

namespace Core.DTO
{
    public class LivroDTO
    {
        public uint Id { get; set; }

        public string Isbn { get; set; } = null!;

        public string Nome { get; set; } = null!;

        public string? NomeEditora { get; set; }

    }
}
