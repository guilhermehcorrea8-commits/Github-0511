// • Tipos Numéricos / Fundamentais:
//     ◦ b: Variável do tipo bool (booleano).
//     ◦ ch: Variável do tipo char.
//     ◦ bt: Variável do tipo byte.
//     ◦ i: Variável do tipo int (inteiro), frequentemente usada como contador em loops.
//     ◦ i2: Variável inteira usada em exemplos de atribuição e incremento/decremento.
//     ◦ i3: Variável inteira usada em exemplos de atribuição.
//     ◦ e: Variável inteira usada em exemplos de atribuição e conversão implícita.
//     ◦ l: Variável do tipo long.
//     ◦ f: Variável do tipo float.
//     ◦ d, d2: Variáveis do tipo decimal.
//     ◦ x: Variável inteira usada para armazenar o resultado da conversão TryParse.
//     ◦ yearOfBirth: Variável que armazena o ano de nascimento do usuário, sendo do tipo inteiro (int).
//     ◦ age: Variável que armazena a idade calculada, sendo do tipo inteiro (int).
// • Strings:
//     ◦ s: Variável do tipo string.
//     ◦ name: Variável do tipo string utilizada para armazenar o nome do usuário/titular da conta.
//     ◦ json: Variável do tipo string que armazena um objeto serializado no formato JSON.
// • Coleções e Tipos Complexos:
//     ◦ names: Variável do tipo array de string.
//     ◦ numbers: Variável do tipo array ou lista de inteiros, usada em exemplos de exceções e consultas LINQ.
//     ◦ t, t2: Variáveis de instância da classe customizada Test.
//     ◦ e: Variável utilizada dentro do bloco catch para receber o objeto da exceção.
//     ◦ account1, account2: Variáveis de instância da classe BankAccount.
//     ◦ logger: Variável de instância que armazena um objeto que implementa a interface ILogger (por exemplo, ConsoleLogger ou FileLogger).
//     ◦ accounts: Variável do tipo List<BankAccount> (lista genérica).
//     ◦ store: Variável de instância da classe genérica customizada DataStore<T>.
//     ◦ calculate: Variável do tipo Calculate (delegate customizado).
//     ◦ query, query2: Variáveis que armazenam o resultado de uma consulta LINQ.
//     ◦ task: Variável que armazena uma instância de Task para operações assíncronas.
// Classes, Interfaces e Tipos
// O vídeo aborda tipos fundamentais, classes estáticas, classes customizadas, interfaces e tipos genéricos:
// • Tipos Fundamentais (Aliases em C#):
//     ◦ bool (Boolean).
//     ◦ char.
//     ◦ byte.
//     ◦ int (Representa Int32).
//     ◦ long (Para números absurdamente grandes, 64 bits).
//     ◦ float (Ponto flutuante, single).
//     ◦ double (Ponto flutuante de dupla precisão).
//     ◦ decimal (Maior precisão, usado para moeda).
//     ◦ string (Tipo de referência, que age como tipo de valor, armazena texto).
//     ◦ void (Tipo de retorno para métodos que não retornam nada).
// • Classes da Plataforma .NET/System:
//     ◦ Console: Classe estática, membro do namespace System, usada para I/O (entrada/saída) no console.
//     ◦ System.Object: Tipo base de todos os objetos em C#.
//     ◦ Exception: Classe base para todas as exceções.
//     ◦ NullReferenceException: Exceção lançada ao tentar usar um membro de referência nula.
//     ◦ IndexOutOfRangeException: Exceção lançada ao acessar um índice fora dos limites de um array ou coleção.
//     ◦ ArgumentException: Exceção usada para argumentos inválidos.
//     ◦ File: Classe estática do namespace System.IO para manipulação de arquivos.
//     ◦ Random: Classe usada para gerar números aleatórios.
//     ◦ Thread: Classe de baixo nível para manipulação de threads.
//     ◦ Task<T>: Classe que abstrai o uso de threads e gerencia operações assíncronas.
//     ◦ System.Text.Json.JsonSerializer: Classe estática usada para serializar e desserializar objetos para/de JSON.
// • Coleções e Tipos Genéricos:
//     ◦ List<T>: Tipo genérico que permite adicionar e remover itens dinamicamente, diferentemente de arrays.
//     ◦ IEnumerable<T>: Interface que implementa métodos de extensão LINQ e representa coleções enumeráveis.
//     ◦ Func<T>: Tipo delegado genérico que representa métodos que sempre retornam um valor.
//     ◦ Action<T>: Tipo delegado genérico que representa métodos que não retornam nada (void).
//     ◦ Enumerable: Classe estática que contém os métodos de extensão LINQ (como Where, Count, Select, etc.).
// • Classes e Interfaces Customizadas (Exemplos):
//     ◦ Test: Classe customizada simples usada para demonstrar tipos de referência.
//     ◦ Program: Classe que, por convenção, contém o ponto de entrada da aplicação (o método Main).
//     ◦ Bank Account: Classe customizada que define atributos (name, balance) e comportamentos (Deposit) de uma conta bancária.
//     ◦ ILogger: Interface que declara um contrato público (Log) para serviços de logging.
//     ◦ ConsoleLogger: Classe que implementa ILogger escrevendo mensagens no console.
//     ◦ FileLogger: Classe que implementa ILogger escrevendo mensagens em um arquivo.
//     ◦ DataStore<T>: Classe customizada genérica que armazena informações de um tipo genérico T.
//     ◦ Calculate: Tipo delegado customizado.
//////////////////////////////////////////////////////////////////////////////////
// // write "Hello World" to the console
// Console.WriteLine("Hello World");
// int i = 10;
// Console.WriteLine(i2);
// i2++;
// string name = Console.ReadLine();
// Console.WriteLine("Olá " + name + "!");
// Console.WriteLine($"Olá {name}!");
// int yearOfBirth = int.Parse(Console.ReadLine());
// long L = i;
// i = (int)L;
// L.ToString()
// int.TryParse("42", out int x);

// if (age >= 18) { Console.WriteLine("Você é maior de idade"); }
// else { Console.WriteLine("Você é menor de idade"); }
// if (age >= 18 && name == "Fred")
// i = i2 == 42 ? 10 : 20;
// try { Console.WriteLine(s.Length); } catch (NullReferenceException ex) { Console.WriteLine("Erro de referência nula"); }
// catch (Exception e)

// string[] names = { "Fred", "Mariana" };
// names.Length
// for (int i = 0; i < names.Length; i++) { Console.WriteLine(names[i]); }
// foreach (string name in names) { Console.WriteLine(name); }

// public class BankAccount { private decimal balance; public decimal Balance { get; private set; } }
// public BankAccount(string name, decimal balance) { this.name = name; this.balance = balance; }
// balance += amount;
// public interface ILogger { void Log(string message); }
// public class ConsoleLogger : ILogger { ... }
// public delegate int Calculate(int x, int y);
// List<BankAccount> accounts = new List<BankAccount>();
// public class DataStore<T> { public T Value { get; set; } }
// var result = (x, y) => x + y;
// public static void WriteLine(this string text, ConsoleColor color)
// [JsonConstructor]

// var query = from number in numbers where number < 10 select number;
// var query2 = numbers.Where(number => number < 10);
// numbers.ToList()
// numbers.FirstOrDefault(n => n > 42)
// accounts.Select(account => account.Name)
// accounts.GroupBy(a => a.Branch)
// Thread.Sleep(5000);
// Task.Run(() => Thread.Sleep(5000));
// public static async Task Main(string[] args)
// await task;
//////////////////////////////////////////////////////////////////////////
