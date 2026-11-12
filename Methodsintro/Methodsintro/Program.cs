//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//1. Kitab etiketi çap et

//void PrintBookLabel(string bookname, string author)
//{
//    Console.WriteLine($"book name: {bookname}\n author: {author}");
//}
//PrintBookLabel("Cinayet ve Ceza", "Fyodor dostoyevski");



//string createbooklabel(string bookname, string author)
//{
//    return $"book name: {bookname},\n author: {author}";
//}
//Console.WriteLine("kitabin adin qeyd edin:");
//string bookname = Console.ReadLine();
//Console.WriteLine("kitabin yazarini qeyd edin:");
//string authorname = Console.ReadLine();
//Console.WriteLine(createbooklabel(bookname, authorname));



//2. Sifarişin ümumi məbləğini hesabla......................

//void PrintOrderTotal(decimal price, int count)
//{
//    decimal total = price * count;
//    Console.WriteLine($"Ümumi məbləğ: {total} AZN");
//}

//Console.WriteLine("Məhsulun qiymətini daxil edin:");
//decimal price = decimal.Parse(Console.ReadLine());

//Console.WriteLine("Məhsulun sayını daxil edin:");
//int count = int.Parse(Console.ReadLine());

//PrintOrderTotal(price, count);




//decimal CalculateTotal(decimal price, int count)
//{
//    return price * count;
//}

//Console.WriteLine("Məhsulun qiymətini daxil edin:");
//decimal price = decimal.Parse(Console.ReadLine());

//Console.WriteLine("Məhsulun sayını daxil edin:");
//int count = int.Parse(Console.ReadLine());

//decimal result = CalculateTotal(price, count);
//Console.WriteLine($"Ümumi məbləğ: {result} AZN");







//3. Yığım planını göstər.................................



//void PrintSavingsPlan(int days, decimal dailyAmount)
//{
//    decimal total = 0;

//    for (int day = 1; day <= days; day++)
//    {
//        total += dailyAmount;
//        Console.WriteLine($"{day}-ci gün: {total} manat");
//    }
//}

//PrintSavingsPlan(3, 10m);


//string CreateSavingsPlan(int days, decimal dailyAmount)
//{
//    decimal total = 0;
//    string plan = "";

//    for (int day = 1; day <= days; day++)
//    {
//        total += dailyAmount;
//        plan += $"Gün {day}: {total} manat\n";
//    }

//    return plan;
//}

//Console.WriteLine("Gün sayını daxil edin:");
//int days = int.Parse(Console.ReadLine());

//Console.WriteLine("Hər gün yığılacaq məbləği daxil edin:");
//decimal dailyAmount = decimal.Parse(Console.ReadLine());

//string result = CreateSavingsPlan(days, dailyAmount);
//Console.WriteLine(result);




//4. Şifrənin tələblərə uyğunluğunu yoxla..................................



//void PrintPasswordResult(string password)
//{
//    bool hasDigit = false;

//    foreach (char symbol in password)
//    {
//        if (char.IsDigit(symbol))
//        {
//            hasDigit = true;
//            break;
//        }
//    }

//    if (password.Length >= 8 && hasDigit)
//    {
//        Console.WriteLine("Şifrə uyğundur.");
//    }
//    else
//    {
//        Console.WriteLine("Şifrə uyğun deyil.");
//    }
//}

//Console.WriteLine("Şifrəni daxil edin:");
//string password = Console.ReadLine();

//PrintPasswordResult(password);




//bool IsValidPassword(string password)
//{
//    bool hasDigit = false;

//    foreach (char symbol in password)
//    {
//        if (char.IsDigit(symbol))
//        {
//            hasDigit = true;
//            break;
//        }
//    }

//    return password.Length >= 8 && hasDigit;
//}

//Console.WriteLine("Şifrəni daxil edin:");
//string password = Console.ReadLine();

//bool result = IsValidPassword(password);
//Console.WriteLine(result);


//5. Kino biletləri üçün qəbz hazırla..................................

//void PrintReceipt(int[] ages)
//{
//    decimal total = 0;

//    foreach (int age in ages)
//    {
//        if (age < 12)
//        {
//            total += 4m;
//        }
//        else if (age <= 64)
//        {
//            total += 8m;
//        }
//        else
//        {
//            total += 6m;
//        }
//    }

//    Console.WriteLine($"Bilet sayı: {ages.Length}");
//    Console.WriteLine($"Ümumi məbləğ: {total} AZN");
//}

//int[] ages = { 10, 25, 70 };
//PrintReceipt(ages);


//decimal GetTicketPrice(int age)
//{
//    if (age < 12)
//    {
//        return 4m;
//    }
//    else if (age <= 64)
//    {
//        return 8m;
//    }
//    else
//    {
//        return 6m;
//    }
//}

//decimal CalculateGroupTotal(int[] ages)
//{
//    decimal total = 0;

//    foreach (int age in ages)
//    {
//        total += GetTicketPrice(age);
//    }

//    return total;
//}

//Console.WriteLine("Tamaşaçı sayını daxil edin:");
//int count = int.Parse(Console.ReadLine());

//int[] ages = new int[count];

//for (int i = 0; i < ages.Length; i++)
//{
//    Console.WriteLine($"{i + 1}-ci tamaşaçının yaşını daxil edin:");
//    ages[i] = int.Parse(Console.ReadLine());
//}

//decimal result = CalculateGroupTotal(ages);

//Console.WriteLine($"Bilet sayı: {ages.Length}");
//Console.WriteLine($"Ümumi məbləğ: {result} AZN");




//6. Massivin ədədi ortasını hesabla ..................................

//void PrintAverage(int[] numbers)
//{
//    if (numbers.Length == 0)
//    {
//        Console.WriteLine("Massiv boşdur.");
//        return;
//    }
//    int count = numbers.Length;
//    int sum = 0;
//    foreach (int number in numbers)
//    {
//        sum += number;
//    }
//    double average = (double)sum / count;
//    Console.WriteLine($"Massivin ədədi ortası: {average}");
//}

//Console.Write("Neçə ədəd daxil edəcəksən? ");
//int n = int.Parse(Console.ReadLine());

//int[] numbers = new int[n];

//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.Write($"{i + 1}-ci ədədi daxil et: ");
//    numbers[i] = int.Parse(Console.ReadLine());
//}
//PrintAverage(numbers);



// double CalculateAverage(int[] numbers)
//{
//    if (numbers.Length == 0)
//    {
//        return 0;
//    }
//    double sum = 0;
//    foreach (int number in numbers)
//    {   
//        sum += number;
//    }
//    return sum / numbers.Length;

//}
//Console.Write("Neçə ədəd daxil edəcəksən? ");
//int n = int.Parse(Console.ReadLine());

//int[] numbers = new int[n];

//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.Write($"{i + 1}-ci ədədi daxil et: ");
//    numbers[i] = int.Parse(Console.ReadLine());
//}
//double result = CalculateAverage(numbers);
//Console.WriteLine($"Massivin ədədi ortası: {result}");  
//CalculateAverage(numbers);



//7. Mənfi ədədləri sıfırla əvəz et..................................   
//void ReplaceNegativesWithZero(int[] numbers)
//{
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < 0)
//        {
//            numbers[i] = 0;
//        }
//    }
//}
//int[] numbers = { -2, 3, -4, 5, -6 };

//Console.Write("Əvvəl: ");
//foreach (int number in numbers)
//{
//    Console.Write(number + " ");
//}

//ReplaceNegativesWithZero(numbers);

//Console.WriteLine();
//Console.Write("Sonra: ");
//foreach (int number in numbers)
//{
//    Console.Write(number + " ");
//}


//int[] ReplaceNegativesWithZero(int[] numbers)
//{
//    int[] result = new int[numbers.Length];
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < 0)
//        {
//            result[i] = 0;
//        }
//        else
//        {
//            result[i] = numbers[i];
//        }
//    }
//    return result;

//}
//int[] numbers = { -2, 3, -4, 5, -6 };

//int[] result = ReplaceNegativesWithZero(numbers);
//Console.Write("Nəticə: ");
//foreach (int number in result)
//{
//    Console.Write(number + " ");
//}


//8. Gündəlik temperatur fərqlərini hesabla...................................

//void PrintTemperatureChanges(double[] temperatures)
//{
//    for (int i = 0; i < temperatures.Length - 1; i++)
//    {
//        double change = temperatures[i + 1] - temperatures[i];
//        Console.Write($" {change} °C , ");
//    }
//}

//double[] temperatures = { 20, 22, 19, 25, 21 };
//PrintTemperatureChanges(temperatures);

//int[] CalculateTemperatureChanges(double[] temperatures) { 
//    int[] changes = new int[temperatures.Length - 1];
//    for (int i = 0; i < temperatures.Length - 1; i++)
//    {
//        changes[i] = (int)(temperatures[i + 1] - temperatures[i]);
//    }
//    return changes;
//}
//double[] temperatures = { 20, 22, 19, 25, 21 };
//int[] temperatureChanges = CalculateTemperatureChanges(temperatures);
//Console.WriteLine("Gündəlik temperatur fərqləri:");
//foreach (int change in temperatureChanges)
//{
//    Console.Write($"{change} °C , ");
//}