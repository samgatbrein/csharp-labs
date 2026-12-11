using System;

struct TRAIN
{
    public string Punkt;
    public int Nomer;
    public string Time;
}

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        TRAIN[] trains = new TRAIN[5];

        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine($"--- {i + 1}-жазба ---");

            Console.Write("Баратын пункті: ");
            trains[i].Punkt = Console.ReadLine();

            if (i == 0)
            {
                trains[i].Nomer = 108;
                Console.WriteLine("Поезд нөмірі: 108 (жеке жазба)");
            }
            else
            {
                int nomer;
                Console.Write("Поезд нөмірі: ");
                while (!int.TryParse(Console.ReadLine(), out nomer))
                {
                    Console.Write("Сан енгізіңіз: ");
                }
                trains[i].Nomer = nomer;
            }

            Console.Write("Жүру уақыты (мысалы, 14:30): ");
            trains[i].Time = Console.ReadLine();
        }

        Console.WriteLine();
        PrintTable(trains);

        SortByNomer(trains);

        Console.WriteLine();
        Console.WriteLine("Поезд нөмірі бойынша сұрыпталған кесте:");
        PrintTable(trains);

        SearchByNomer(trains);
    }

    static void SearchByNomer(TRAIN[] trains)
    {
        int searchNomer;
        Console.Write("Іздейтін поезд нөмірі: ");
        while (!int.TryParse(Console.ReadLine(), out searchNomer))
        {
            Console.Write("Сан енгізіңіз: ");
        }

        bool found = false;
        for (int i = 0; i < trains.Length; i++)
        {
            if (trains[i].Nomer == searchNomer)
            {
                Console.WriteLine("{0,-20} {1,-12} {2,-10}",
                    trains[i].Punkt, trains[i].Nomer, trains[i].Time);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("табылмады");
        }
    }

    static void SortByNomer(TRAIN[] trains)
    {
        for (int i = 0; i < trains.Length - 1; i++)
        {
            for (int j = 0; j < trains.Length - 1 - i; j++)
            {
                if (trains[j].Nomer > trains[j + 1].Nomer)
                {
                    TRAIN temp = trains[j];
                    trains[j] = trains[j + 1];
                    trains[j + 1] = temp;
                }
            }
        }
    }

    static void PrintTable(TRAIN[] trains)
    {
        Console.WriteLine("{0,-4} {1,-20} {2,-12} {3,-10}", "№", "Баратын пункті", "Поезд нөмірі", "Жүру уақыты");
        Console.WriteLine(new string('-', 50));
        for (int i = 0; i < trains.Length; i++)
        {
            Console.WriteLine("{0,-4} {1,-20} {2,-12} {3,-10}",
                i + 1, trains[i].Punkt, trains[i].Nomer, trains[i].Time);
        }
    }
}
