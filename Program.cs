

int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };

int sum = 0;
int count = 0;

foreach (int points in pointsPerLab)
{
    if (points < 0)
    {
        continue;
    }

    sum += points;
    count++;
}

Console.WriteLine($"Сумма баллов за сданные работы: {sum}");
Console.WriteLine($"Количество сданных работ: {count}");


int[] groupIds = { 101, 104, 107, 104, 110 };

bool hasDuplicates = false;

for (int i = 0; i < groupIds.Length; i++)
{
    for (int j = i + 1; j < groupIds.Length; j++)
    {
        if (groupIds[i] == groupIds[j])
        {
            hasDuplicates = true;

            Console.WriteLine($"Найдены повторения: {groupIds[i]} и {groupIds[j]}");
            break;
        }
    }

    if (hasDuplicates)
    {
        break;
    }
}

if (!hasDuplicates)
{
    Console.WriteLine("Все номера уникальны");
}

int[] numbers = { 10, 20, 30, 40, 50 };

int target = 30;
int index = -1;
bool found = false;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] == target)
    {
        index = i;
        found = true;
        break;
    }
}

if (found)
{
    Console.WriteLine($"Число найдено. Индекс: {index}");
}
else
{
    Console.WriteLine("Число не найдено");
}


int number = 13;
bool isPrime = number > 1;

for (int i = 2; i < number; i++)
{
    if (number % i == 0)
    {
        isPrime = false;
        break;
    }
}

Console.WriteLine(isPrime ? "Число простое" : "Число не простое");


string word = "level";

bool isPalindrome = true;

for (int i = 0; i < word.Length / 2; i++)
{
    if (word[i] != word[word.Length - 1 - i])
    {
        isPalindrome = false;
        break;
    }
}

if (isPalindrome)
{
    Console.WriteLine("Слово является палиндромом");
}
else
{
    Console.WriteLine("Слово не является палиндромом");
}


int N = 50;

long first = 1;
long second = 1;

for (;;)
{
    if (first > N)
    {
        Console.WriteLine($"Первое число больше {N}: {first}");
        break;
    }

    long next = first + second;

    first = second;
    second = next;
}

