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