
using ArquivoLivro;

List<Livro> livros = new List<Livro>();
Operacoes operacao = new Operacoes();
bool sair = false;
livros = operacao.CarregarLivro();

while (!sair)
{
    Console.WriteLine("\n--- Menu ---");
    Console.WriteLine("1 - Cadastrar livro");
    Console.WriteLine("2 - Listar livros");
    Console.WriteLine("3 - Atualizar livro");
    Console.WriteLine("4 - Remover livro");
    Console.WriteLine("5 - Sair");
    Console.Write("Escolha uma opção: ");

    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            livros.Add(operacao.CadastrarLivro());
            break;
        case "2":
            operacao.ExibirLivros(livros);
            break;
        case "3":
            operacao.AtualizarLivro(livros);
            break;
        case "4":
            operacao.RemoverLivro(livros);
            break;
        case "5":
            operacao.SalvarLivros(livros);
            sair = true;
            break;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}
       
    