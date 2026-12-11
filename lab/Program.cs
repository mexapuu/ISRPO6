// // Задание 1.1
// for (int i = 10; i >= 1; i--)
// {
//     Console.WriteLine(i);
// }

// // Задание 1.2
// for (int i = 2; i <= 50; i += 2)
// {
//     Console.WriteLine(i);
// }




// // Задание 2
// int sum3 = 0;
// int count7 = 0;
// for (int i = 1; i <= 100; i++)
// {
//     if (i % 3 == 0)
//     {
//         sum3 += i;
//     }
//     if (i % 7 == 0)
//     {
//         count7++;
//     }
// }
// Console.WriteLine($"Сумма кратных 3: {sum3}");
// Console.WriteLine($"Количество кратных 7: {count7}");




// // Задание 3
// int number = Convert.ToInt32(Console.ReadLine());
// int positiveCount = 0;
// int negativeCount = 0;
// while (number != 0)
// {
//     if (number > 0)
//     {
//         positiveCount++;
//     }
//     else
//     {
//         negativeCount++;
//     }
//     number = Convert.ToInt32(Console.ReadLine());
// }
// Console.WriteLine($"Положительных чисел: {positiveCount}");
// Console.WriteLine($"Отрицательных чисел: {negativeCount}");





// // Задание 4
// bool isGuessed = false;
// for (int attempt = 1; attempt <= 2; attempt++)
// {
//     Console.Write("Введите пароль: ");
//     string? password = Console.ReadLine();
//     if (password == "qwerty")
//     {
//         Console.WriteLine("Доступ разрешён");
//         isGuessed = true;
//         break;
//     }
// }
// if (!isGuessed)
// {
//     Console.WriteLine("Доступ заблокирован");
// }




// // Задание 5
// Console.Write("Введите число от 1 до 9: ");
// int n = Convert.ToInt32(Console.ReadLine());
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine($"{n} x {i} = {n * i}");
// }

// // Задание 6
// for (int i = 1; i <= 30; i++)
// {
//     if (i % 3 == 0)
//     {
//         continue;
//     }
//     if (i % 10 == 0 && i > 20)
//     {
//         break;
//     }
//     Console.WriteLine(i);
// }



// Итоговая задача. Угадай число
int secret = 42;
bool win = false;
for (int attempt = 1; attempt <= 5; attempt++)
{
    Console.Write($"Попытка {attempt}. Введите число: ");
    int guess = Convert.ToInt32(Console.ReadLine());
    if (guess == secret)
    {
        Console.WriteLine($"Победа! Попыток: {attempt}");
        win = true;
        break;
    }
    else if (guess < secret)
    {
        Console.WriteLine("Больше");
    }
    else
    {
        Console.WriteLine("Меньше");
    }
}
if (!win)
{
    Console.WriteLine($"Вы проиграли, число было {secret}");
}

// Дополнительное задание
Console.Write("Введите целое положительное число: ");
int num = Convert.ToInt32(Console.ReadLine());
int digitSum = 0;
int digitCount = 0;
while (num > 0)
{
    digitSum += num % 10;
    digitCount++;
    num /= 10;
}
Console.WriteLine($"Сумма цифр: {digitSum}");
Console.WriteLine($"Количество цифр: {digitCount}");