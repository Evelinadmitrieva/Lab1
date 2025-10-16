using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace калькулятор_Лабораторная
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                bool continueCalculations = true;
                List<string> history = new List<string>();

                while (continueCalculations)
                {
                    Console.WriteLine("Введите первое целое число:");
                    int num1 = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Введите второе целое число:");
                    int num2 = Convert.ToInt32(Console.ReadLine());

                    while (true)
                    {
                        Console.WriteLine("\nВыберите операцию:\n" +
                                          "1. Сложение (+)\n" +
                                          "2. Вычитание (-)\n" +
                                          "3. Умножение (*)\n" +
                                          "4. Деление (/)\n" +
                                          "5. Выход");

                        string input = Console.ReadLine();
                        int choice;

                        if (!int.TryParse(input, out choice) || choice < 1 || choice > 5)
                        {
                            Console.WriteLine("Ошибка: выбрана неверная операция. Попробуйте снова.");
                            continue;
                        }

                        if (choice == 5)
                        {
                            continueCalculations = false;
                            break;
                        }

                        int result = 0;
                        bool validOperation = true;
                        string operationSymbol = "";

                        switch (choice)
                        {
                            case 1:
                                result = num1 + num2;
                                operationSymbol = "+";
                                break;
                            case 2:
                                result = num1 - num2;
                                operationSymbol = "-";
                                break;
                            case 3:
                                result = num1 * num2;
                                operationSymbol = "*";
                                break;
                            case 4:
                                if (num2 == 0)
                                {
                                    Console.WriteLine("Ошибка: деление на ноль невозможно.");
                                    validOperation = false;
                                }
                                else
                                {
                                    result = num1 / num2;
                                    operationSymbol = "/";
                                }
                                break;
                        }

                        if (validOperation)
                        {
                            string operationRecord = $"{num1} {operationSymbol} {num2} = {result}";
                            Console.WriteLine(operationRecord);

                            // Добавляем в историю и ограничиваем размер 5
                            history.Add(operationRecord);
                            if (history.Count > 5)
                            {
                                history.RemoveAt(0);
                            }

                            // Вывод истории
                            Console.WriteLine("\nИстория последних операций:");
                            foreach (var record in history)
                            {
                                Console.WriteLine(record);
                            }
                        }

                        Console.WriteLine();
                        break; // Возврат к вводу новых чисел
                        Console.WriteLine("Программа завершена.");
                    }
                }
            }
            
        }

    }
}
