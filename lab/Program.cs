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




// Задание 2
int sum3 = 0;
int count7 = 0;
for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0)
    {
        sum3 += i;
    }
    if (i % 7 == 0)
    {
        count7++;
    }
}
Console.WriteLine($"Сумма кратных 3: {sum3}");
Console.WriteLine($"Количество кратных 7: {count7}");