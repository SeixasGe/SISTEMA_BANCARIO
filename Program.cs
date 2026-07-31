using System;
using SISTEMA_BANCARIO.Models;

namespace SISTEMA_BANCARIO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TESTANDO CONTA CORRENTE ===");
            ContaCorrente cc = new ContaCorrente("Ana", "1001", 500m);
            Console.WriteLine($"Titular: {cc.Titular} | Saldo Inicial: R$ {cc.Saldo}");

            cc.Depositar(200m);
            Console.WriteLine($"Após depositar R$ 200: Saldo = R$ {cc.Saldo}");

            cc.Sacar(800m); 
            Console.WriteLine($"Após sacar R$ 800 (usando limite): Saldo = R$ {cc.Saldo}");

            Console.WriteLine("\n=== TESTANDO CONTA POUPANÇA ===");
            ContaPoupanca cp = new ContaPoupanca("Carlos", "2002", 500m);
            Console.WriteLine($"Titular: {cp.Titular} | Saldo Inicial: R$ {cp.Saldo}");

            cp.Depositar(300m);
            Console.WriteLine($"Após depositar R$ 300: Saldo = R$ {cp.Saldo}");

            cp.Sacar(200m);
            Console.WriteLine($"Após sacar R$ 200: Saldo = R$ {cp.Saldo}");
        }
    }
}