Console.WriteLine("<------Wybierz opcje------>");
Console.WriteLine("1. 3-5 poziomowa choinka");
Console.WriteLine("2. 6-9 poziomowa choinka");
Console.WriteLine("3. 10-15 poziomowa choinka");
Console.WriteLine("4. Wyjdz z programu");

switch (Console.ReadLine())
{
    case "1":
        Console.WriteLine("Wybrales 3-5 poziomowa choinke");
        Console.WriteLine("Podaj liczbe poziomow (3-5): ");
        int poziomy1 = Convert.ToInt32(Console.ReadLine());
        if (poziomy1 < 3 || poziomy1 > 5)
        {
            Console.WriteLine("Niepoprawna liczba poziomow. Wybierz liczbe od 3 do 5.");
            return;
        }
        for (int i = 0; i < poziomy1; i++)
        {
            for (int j = 0; j < poziomy1 - i - 1; j++)
            {
                Console.Write(" ");
            }
            for (int j = 0; j < i * 2 + 1; j++)
            {
               Console.Write("*");
            }
            Console.WriteLine();
        }
        break;
    case "2":
        Console.WriteLine("Wybrales 6-9 poziomowa choinke");
        Console.WriteLine("Podaj liczbe poziomow (6-9): ");
        int poziomy2 = Convert.ToInt32(Console.ReadLine());
        if (poziomy2 < 6 || poziomy2 > 9)
        {
            Console.WriteLine("Niepoprawna liczba poziomow. Wybierz liczbe od 6 do 9.");
            return;
        }
        for (int i = 0; i < poziomy2; i++)
        {
            for (int j = 0; j < poziomy2 - i - 1; j++)
            {
                Console.Write(" ");
            }
            for (int j = 0; j < i * 2 + 1; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        break;
    case "3":
        Console.WriteLine("Wybrales 10-15 poziomowa choinke");
        Console.WriteLine("Podaj liczbe poziomow (10-15): ");
        int poziomy3 = Convert.ToInt32(Console.ReadLine());
        if (poziomy3 < 10 )
        {
            Console.WriteLine("Niepoprawna liczba poziomow. Wybierz liczbe od 10 do 15.");
            return;
        }
        else if (poziomy3 > 15)
        {
            Console.WriteLine("Choinka jest za duza baranie sonsiadowi dziure w podlodze zrobisz!");
            return;
        }
        for (int i = 0; i < poziomy3; i++)
        {
            for (int j = 0; j < poziomy3 - i - 1; j++)
            {
                Console.Write(" ");
            }
            for (int j = 0; j < i * 2 + 1; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        break;
    case "4":
        Console.WriteLine("Wyjscie z programu...");
        break;
    default:
        Console.WriteLine("Nie ma takiej opcji w menu!");
        break;
}

