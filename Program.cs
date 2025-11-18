// ═══════════════════════════════════════════════
//    CALCULADORA BÁSICA EN C# - ¡Funciona ya!
// ═══════════════════════════════════════════════

Console.WriteLine("=== CALCULADORA BÁSICA ===");
Console.WriteLine();

Console.Write("Dime el primer número: ");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Dime el segundo número: ");
double num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine();
Console.WriteLine("Elige la operación:");
Console.WriteLine("1 → Sumar (+)");
Console.WriteLine("2 → Restar (-)");
Console.WriteLine("3 → Multiplicar (×)");
Console.WriteLine("4 → Dividir (÷)");
Console.Write("¿Qué operación quieres? (1-4): ");

string opcion = Console.ReadLine();
double resultado = 0;
string operacion = "";

switch (opcion)
{
    case "1":
        resultado = num1 + num2;
        operacion = "+";
        break;
    case "2":
        resultado = num1 - num2;
        operacion = "-";
        break;
    case "3":
        resultado = num1 * num2;
        operacion = "×";
        break;
    case "4":
        if (num2 == 0)
        {
            Console.WriteLine("¡ERROR! No se puede dividir por cero.");
            return; // sale del programa
        }
        resultado = num1 / num2;
        operacion = "÷";
        break;
    default:
        Console.WriteLine("Opción no válida. Adiós.");
        return;
}

Console.WriteLine();
Console.WriteLine($"─── RESULTADO ───");
Console.WriteLine($"{num1} {operacion} {num2} = {resultado}");
Console.WriteLine();
Console.WriteLine("¡Listo! Pulsa cualquier tecla para cerrar...");
Console.ReadKey();