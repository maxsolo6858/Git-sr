
using System;
   class App{
    static int Subtract(int a, int b)
    {
        return a - b;
    }
static void Main() {
           Console.WriteLine("Калькулятор v2.0-FINAL");
           Console.Write("Введите первое число: ");
           double a = Convert.ToDouble(Console.ReadLine());
           Console.Write("Введите второе число: ");
           double b = Convert.ToDouble(Console.ReadLine());
           Console.Write("Выберите операцию (+, -, *): ");
           string op = Console.ReadLine();

           double result;
           if(op == "+") result = a + b;
           else if(op == "-") result = a - b;
           else if(op == "*") result = a * b;
        else
        {
            Console.WriteLine("Неизвестная операция");

            return;
        }

        Console.WriteLine("Результат: " + result);
       }
   }
       
