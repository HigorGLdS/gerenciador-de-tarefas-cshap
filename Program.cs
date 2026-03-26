using System;
using GerenciadorTarefas;

class Program
{
    static void Main()
    {
        TaskManager gerenciador = new TaskManager();

        while (true)
        {
            Console.WriteLine("\n==== GERENCIADOR DE TAREFAS ====");
            Console.WriteLine("1 - Adicionar tarefa");
            Console.WriteLine("2 - Listar tarefas");
            Console.WriteLine("3 - Concluir Tarefa");
            Console.WriteLine("4 - Remover tarefa");
            Console.WriteLine("5 - Sair");

            Console.Write("Escolha: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o nome da tarefa: ");
                    string nome = Console.ReadLine();
                    gerenciador.AdicionarTarefa(nome);
                    break;

                case "2":
                    gerenciador.ListarTarefas();
                    break;

                case "3":
                    gerenciador.ListarTarefas();
                    Console.WriteLine("Numero da tarefa: ");
                    int concluir = int.Parse(Console.ReadLine()) - 1;
                    gerenciador.ConcluirTarefa(concluir);
                    break;

                case "4":
                    gerenciador.ListarTarefas();
                    Console.WriteLine("Numero da tarefa: ");
                    int remover = int.Parse(Console.ReadLine()) - 1;
                    gerenciador.RemoverTarefa(remover);
                    break;

                case "5":
                    return;
            }
        }
    }
}