using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorTarefas
{
   
    public class Tarefa
    {
        public string Nome { get; set; }
        public bool Concluida { get; set; }

        public Tarefa(string nome)
        {
            Nome = nome;
            Concluida = false;
        }

        public override string ToString()
        {
            string status = Concluida ? "✔" : "❌";
            return $"{status} {Nome}";
        }
    }
}
