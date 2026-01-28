using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Programas_C_.Models
{
    public class Pessoa
    {

        /*
        crair propriedade Funções abaixo utilize prop 
        para tirar a sugestão do VSCODE é necessario adicionar um "Required" após o Public 
        isso transforma o objeto "name" em um objeto obrigatório, caso seja feito isso tambem é necessario
        alterar no program.cs siga o comentario
        */ 
     public string Name { get; set; }
      public int Age { get; set; }


        public void apresentar()
        {
            Console.WriteLine($"Olá, meu nome é {Name} e tenho {Age} anos");
        }
    }
}