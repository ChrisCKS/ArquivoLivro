using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquivoLivro
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor {  get; set; }
        public string Categoria { get; set; }

        public Livro(string titulo, string autor, string categoria) 
        {
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
        }
    }
}
