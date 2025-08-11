using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Digite sua nota de t1:");
        float t1 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("Digite sua nota de p1:");
        float p1 = Convert.ToSingle(Console.ReadLine());

        // Média ponderada da primeira unidade (30% trabalho + 70% prova)
        float n1 = t1 * 0.3f + p1 * 0.7f;

        Console.WriteLine("Digite sua nota de t2:");
        float t2 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("Digite sua nota de p2:");
        float p2 = Convert.ToSingle(Console.ReadLine());

        // Média ponderada da segunda unidade
        float n2 = t2 * 0.3f + p2 * 0.7f;

        // Média final (média simples entre n1 e n2)
        float n = (n1 + n2) / 2f;

        Console.WriteLine($"Média 1 (n1): {n1:F2}");
        Console.WriteLine($"Média 2 (n2): {n2:F2}");
        Console.WriteLine($"Média final: {n:F2}");

        // Exemplo de condição: aprovado se média >= 6.0
        if (n >= 6.0f)
        {
            Console.WriteLine("Resultado: Aprovado!");
        }
        else
        {
            Console.WriteLine("Resultado: Reprovado.");
        }
    }
}
