/*Criar um dicionário que represente um aluno, com uma lista de notas, e mostre a média de suas notas na tela.*/

Dictionary<string, List<int>> listaAlunos = new Dictionary<string, List<int>>();


void tituloPrincipal()
{
    Console.WriteLine(@"
█▀▀ █ █▀▀ █░█ ▄▀█   █▀▄ █▀▀   ▄▀█ █░░ █░█ █▄░█ █▀█ █▀
█▀░ █ █▄▄ █▀█ █▀█   █▄▀ ██▄   █▀█ █▄▄ █▄█ █░▀█ █▄█ ▄█");
}

void startSystem()
{
    tituloPrincipal();
    Console.WriteLine("\nDigite 1 para registrar Alunos");
    Console.WriteLine("Digite 2 para verificar lista de alunos");
    Console.WriteLine("Digite 3 para inserir nota para os alunos");
    Console.WriteLine("Digite 4 para sair\n");

    string input = Console.ReadLine()!;
    int opcao = int.Parse(input);

    switch (opcao)
    {
        case 1:
            registraAlunos();
            break;
        case 2:
            Console.WriteLine("Verificar Alunos");
            break;
        case 3:
            Console.WriteLine("Registrar nota");
            break;
        case 4:
            Console.WriteLine("Saindo do programa");
            break;
        default:
            Console.WriteLine("Opção inválida! Escolha uma das alternativas corretas");
            break;
    }
}

void registraAlunos()
{
    Console.Clear();
    Console.WriteLine(@"
█▀█ █▀▀ █▀▀ █ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   ▄▀█ █░░ █░█ █▄░█ █▀█
█▀▄ ██▄ █▄█ █ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █▀█ █▄▄ █▄█ █░▀█ █▄█");
    Console.Write("\nDigite o nome do Aluno: ");
    string nome = Console.ReadLine()!;
    listaAlunos.Add(nome, new List<int>());
    Console.WriteLine($"\nAluno {nome} registrado com sucesso!");
    Thread.Sleep(2500);
    Console.Clear();
    startSystem();
}

startSystem();