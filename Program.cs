using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace laba
{
    interface IMovement
    {
        public void AddToStack(Auto item);
        public void RemoveFromStack(Auto item);
    }
    public class Auto
    {
        public string Number { get; private set; }
        public Auto(string number)
        {
            Number = number;
        }
        public override string ToString()
        {
            return $"{Number}";
        }
        public override bool Equals(object? obj)
        {
            return obj is Auto a && Number == a.Number ;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Number);
        }
    }
    public class Stack : IMovement
    {
        public Auto[] Items { get; private set; }
        private int count = 0;
        public int[] delCount { get; private set; }
        public int del { get; private set; }
        public Stack( int capacity = 10)
        {
            Items = new Auto[capacity];
            count = 0;
            delCount = new int[capacity];
        }
        public void Resize()
        {
            int newCapacity = Math.Max(Items.Length * 2, Items.Length + 1);
            Auto[] newArray = new Auto[newCapacity];
            Array.Copy(Items, 0, newArray, 0, count);
            Items = newArray;
            int[] newDelCount = new int[newCapacity];
            Array.Copy(delCount, 0, newDelCount, 0, Math.Min(count, delCount.Length));
            delCount = newDelCount;
        }

        public void AddToStack(Auto item)
        {
            if (count == Items.Length)
            {
                Resize();
            }
            Items[count] = item;
            count++;
        }
        public bool Contains(Auto item)
        {
            for (int i = 0; i < count; i++)
            {
                if (Items[i] != null && Items[i]!.Equals(item))
                    return true;
            }
            return false;
        }
        public void RemoveFromStack(Auto item)
        {
            if (count == 0)
            {
                throw new InvalidOperationException("Парковка пуста.");
            }

            int index = -1;
            for (int i = 0; i < count; i++)
            {
                if (Items[i] != null && Items[i]!.Equals(item))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
            {
                throw new InvalidOperationException("Автомобиль не найден на парковке.");
            }

            // Сохранить количество уступок удаляемого авто
            int removedDel = delCount[index];

            // Все машины справа от удаляемой уступают (увеличиваем счётчики)
            for (int j = index + 1; j < count; j++)
            {
                delCount[j] += 1;
            }

            // Сдвиг влево внутри фактического диапазона [0, count-1]
            for (int j = index + 1; j < count; j++)
            {
                Items[j - 1] = Items[j];
                delCount[j - 1] = delCount[j];
            }

            // Очистить последний элемент
            Items[count - 1] = null!;
            delCount[count - 1] = 0;
            count--;
            del = removedDel;
        }
        
    }

    class Program
    {
        public static void Main()
        {
            Stack parking = new Stack();
            bool flag = true;
            Console.WriteLine($"Добро пожаловать на парковку!");
            while (flag)
            {
               Console.WriteLine($"\nВведите <заехать> или <уехать>." +
                $"\nЕсли хотите закрыть программу: <закрыть>");
                string? comm = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(comm))
                {
                    Console.WriteLine("Пустая команда. Попробуйте снова.");
                    continue;
                }
                switch (comm.Trim())
                {
                    case "заехать":
                        Console.WriteLine("Введите номер автомобиля:");
                        string? lineIn = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(lineIn))
                        {
                            Console.WriteLine("Некорректный ввод.");
                            break;
                        }
                        Auto auto = new Auto(lineIn.Trim());
                        if (parking.Contains(auto))
                        {
                            Console.WriteLine("Автомобиль с таким номером уже на парковке.");
                            break;
                        }
                        parking.AddToStack(auto);
                        Console.WriteLine($"Автомобиль {auto} заехал на парковку.");
                        break;
                    case "уехать":
                        Console.WriteLine("Введите номер автомобиля:");
                        string? lineOut = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(lineOut))
                        {
                            Console.WriteLine("Некорректный ввод.");
                            break;
                        }
                        Auto auto2 = new Auto(lineOut.Trim());
                        try
                        {
                            parking.RemoveFromStack(auto2);
                            Console.WriteLine($"Автомобиль {auto2} уехал с парковки.\nУступал дорогу другим автомобилям: {parking.del} раз.");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case "закрыть":
                        Console.WriteLine("Программа закрыта.");
                        flag = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;      
                }
            }
        }  
    }
}