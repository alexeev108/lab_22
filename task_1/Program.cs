using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите размерность массива");
            int n = Convert.ToInt32(Console.ReadLine());

            Func<object, int[]> func1 = new Func<object, int[]>(GetArray);
            Task<int[]> task_1 = new Task<int[]>(func1, n);            

            Action<Task<int[]>> action_1 = new Action<Task<int[]>>(PrintArray);
            Task task_2 = task_1.ContinueWith(action_1);
            task_1.Start();
            task_2.Wait();

            Action<Task<int[]>> action_2 = new Action<Task<int[]>>(Summ);
            Task task_3 = task_1.ContinueWith(action_2);

            Action<Task<int[]>> action_3 = new Action<Task<int[]>>(Max);
            Task task_4 = task_1.ContinueWith(action_3);            
            
            Console.ReadKey();
        }

        static int[] GetArray(object a)
        {
            int n = (int)a;
            int[] array = new int[n];
            Random random = new Random();
            for (int i = 0; i < n; i++)
            {
                array[i] = random.Next(0, 100);
            }
            return array;
        }
        static void PrintArray(Task<int[]> task)
        {
            int[] array = task.Result;
            for (int i = 0; i < array.Count(); i++)
            {
                Console.Write($"{array[i]} ");
            }            
        }
        static void Summ(Task<int[]> task)
        {
            int[] array = task.Result;
            int sum = 0;
            for (int i = 0; i < array.Count() - 1; i++)
            {
                sum += array[i];
            }
            Console.WriteLine();
            Console.WriteLine($"Сумма: {sum}");
        }
        static void Max(Task<int[]> task)
        {
            int[] array = task.Result;
            int max = array[0];
            for (int i = 1; i < array.Count() - 1; i++)
            {
                if (array[i] >= max)
                {
                    max = array[i];
                }
            }
            Console.WriteLine($"Максимальное число: {max}");
        }
    }
}
