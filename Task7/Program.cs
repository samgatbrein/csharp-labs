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
