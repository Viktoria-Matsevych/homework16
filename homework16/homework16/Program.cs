using System.Security.Cryptography;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

int[,] numbers =
{
    {2, 5, 8 },
    {3, 6, 9 },
    {4, 7, 10 }
};

//1.Виведення двомірного масиву
Console.WriteLine("1.Виведення масиву:");

for(int i=0; i < 3; i++)
{
    for(int j = 0; j < 3; j++)
    {
        //Вводимо елемент масиву
        Console.Write(numbers[i, j] + " ");
    }
    Console.WriteLine();
}

//2.Знаходження суми всіх елементів
Console.WriteLine("\n2. Сума всіх елементів:");

int sum = 0;

for(int i = 0; i<3; i++)
{
    for(int j = 0; j < 3;j++)
    {
        //Додаємо кожен елемент до загальної суми
        sum += numbers[i, j];
    }
}

Console.WriteLine("Сума: " + sum);

//3.Знаходження найбільшого елемента
Console.WriteLine("\n3.Найбільший елемент:");

int max = numbers[0, 0];

for(int i=0;i<3;i++)
{
    for(int j=0;j<3;j++)
    {
        //Порівнюємо поточний елемент з найбільшим
        if (numbers[i, j]>max)
        {
            max = numbers[i, j];
        }
    }
}

Console.WriteLine("Найбільше число: " +max);

//4. Знаходження суми кожного рядка
Console.WriteLine("\n4. Сума кожного рядка:");

for(int i = 0;i<3;i++)
{
    int rowSum = 0;

    for(int j = 0;j<3;j++)
    {
        //Додаємо елементи поточного рядка
        rowSum += numbers[i, j];
    }

    Console.WriteLine("Рядок " + (i + 1) + ": " + rowSum);

    //5.Підрахунок парних і непарних чисел
    Console.WriteLine("\n5. Кількість парних і непарних чисел:");

    int even = 0;
    int odd = 0;

    for (int c = 0; c < 3; c++)
    {
        for (int j = 0; j < 3; j++)
        {
            // Перевіряємо, чи число ділиться на 2 без залишку
            if (numbers[c, j] % 2 == 0)
            {
                even++;
            }
            else
            {
                odd++;
            }
        }
    }

    Console.WriteLine("Парних чисел: " + even);
    Console.WriteLine("Непарних чисел: " + odd);
    };
