using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquivoLivro
{
    public class Operacoes
    {
        public Livro CadastrarLivro()
        {
            Console.Write("Titulo: ");
            string titulo = Console.ReadLine();

            Console.Write("Autor: ");
            string autor = (Console.ReadLine());

            Console.Write("Categoria: ");
            string categoria = (Console.ReadLine());

            return new Livro(titulo, autor, categoria);
        }
        public void ExibirLivros(List<Livro> livros)
        {
            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                return;
            }

            foreach (Livro l in livros)
            {
                Console.WriteLine($"Título: {l.Titulo}, Autor: {l.Autor}, Categoria: {l.Categoria}");
            }
        }
        public void RemoverLivro(List<Livro> livros)
        {
            Console.Write("Digite o título do livro a remover: ");
            string titulo = Console.ReadLine();

            Livro Removendo = livros.Find(l => l.Titulo == titulo);
            if (Removendo != null)
            {
                livros.Remove(Removendo);
                Console.WriteLine("Livro removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }
        public void AtualizarLivro(List<Livro> livros)
        {
            Console.Write("Digite o título do livro que voce quer atualizar: ");
            string titulo = Console.ReadLine();

            Livro Atualizando = livros.Find(l => l.Titulo == titulo);
            if (Atualizando != null)
            {
                Console.Write("Novo título: ");
                Atualizando.Titulo = Console.ReadLine();

                Console.WriteLine("Livro atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

        public void SalvarLivros(List<Livro> livros)
        {
            using (StreamWriter writer = new StreamWriter("C:\\Biblioteca\\livros.txt")) //using fecha o arq automaticamente
            {
                foreach (var liv in livros)
                {
                    writer.WriteLine($"{liv.Titulo};{liv.Autor};{liv.Categoria}");  //escrevendo cada livro em uma linha
                    Console.WriteLine("Livro salvo");

                }
            }
        }

        public List<Livro> CarregarLivro() 
        {
            List<Livro> livros = new List<Livro>();
            string filePath = "livros.txt";
            string directoryPath = "C:\\Biblioteca";
            var fullPath = Path.Combine(directoryPath, filePath);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            if (!File.Exists(filePath)) 
            {
                File.Create(fullPath);
            }
            string[] linhas = File.ReadAllLines(filePath); //busca todas as linhas do arq

            foreach (string linha in linhas)
            {
                Console.WriteLine(linha);
                string[] colunas = linha.Split(";");
                Livro livro = new Livro(colunas[0], colunas[1], colunas[2]);
                livros.Add(livro);
            }
            return livros;
        }
    }
}