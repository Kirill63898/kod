int[,] array = new int[3, 4];
int i, j;
Random ran = new Random();
for (i = 0; i < 3; i++)
{
    for (j = 0; j < 4; j++)
    {
        array[i, j] = ran.Next(-100, 100);
        Console.WriteLine($"{array[i, j],5}");
    }
    Console.WriteLine();
}
Console.WriteLine();
for (i = 0; i < 3; i++)
{
    int m = array[i, 0];
    for (j = 0; j < 4; j++)
    {
        if (array[i, j] < m)
        {
            m = array[i, j];
        }
    }

    Console.WriteLine($"строка {i + 1} {m}");
}


