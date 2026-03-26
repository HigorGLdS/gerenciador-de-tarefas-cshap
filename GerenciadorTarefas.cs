using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorTarefas
{
   public class TaskManager
    {
        private List<Tarefa> tarefas = new List<Tarefa>();

        public void AdicionarTarefa(string nome)
        {
            tarefas.Add(new Tarefa(nome));
        }

        public void ListarTarefas()
        {
            if (tarefas.Count == 0)
            {
                Console.WriteLine("Nenhuma tarefa encontrada.");
                return;
            }

            for (int i =0; i < tarefas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tarefas[i]}");
            }
        }

        public void ConcluirTarefa(int indice)
        {
            if (indice >= 0 && indice < tarefas.Count)
            {
                tarefas[indice].Concluida = true;
            }
        }

        public void RemoverTarefa(int indice)
        {
            if (indice >= 0 && indice < tarefas.Count)
            {
                tarefas.RemoveAt(indice);
            }
        }
    }
}
