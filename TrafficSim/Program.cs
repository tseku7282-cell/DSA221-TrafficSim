using TrafficSim;

Console.OutputEncoding = System.Text.Encoding.UTF8;

string[] dirNames = { "Хойд", "Зүүн", "Урд", "Баруун" };

Simulation CreateSimulationFromUser()
{
    Console.Write("Seed оруулна уу (жишээ нь 42): ");
    int seed = int.TryParse(Console.ReadLine(), out int s) ? s : 42;

    Console.Write("Ногоон гэрлийн хугацаа (сек, жишээ нь 5): ");
    int green = int.TryParse(Console.ReadLine(), out int g) && g > 0 ? g : 5;

    Console.Write("Шар гэрлийн хугацаа (сек, жишээ нь 2): ");
    int yellow = int.TryParse(Console.ReadLine(), out int y) && y > 0 ? y : 2;

    double[] probs = new double[4];
    for (int i = 0; i < 4; i++)
    {
        Console.Write($"{dirNames[i]} ({i}) ирэх магадлал (0.0 - 1.0): ");
        probs[i] = double.TryParse(Console.ReadLine(), out double p)
            ? Math.Clamp(p, 0.0, 1.0)
            : 0.3;
    }

    return new Simulation(seed, probs, green, yellow);
}

Simulation sim = CreateSimulationFromUser();

while (true)
{
    Console.WriteLine("\n=== ЗАМЫН УУЛЗВАРЫН СИМУЛЯЦ (ХУВИЛБАР B) ===");
    Console.WriteLine("1. Алхам ажиллуулах (Start / Step)");
    Console.WriteLine("2. Гараар машин нэмэх");
    Console.WriteLine("3. Гэрлийн хугацаа тохируулах");
    Console.WriteLine("4. Осол үүсгэх (чиглэл хаах)");
    Console.WriteLine("5. Сүүлийн ослыг арилгах (Stack Pop)");
    Console.WriteLine("6. Одоогийн төлөв ба статистик харах");
    Console.WriteLine("7. Дахин эхлүүлэх (Restart / Reset)");
    Console.WriteLine("0. Гарах");
    Console.Write("Сонголт: ");

    string? input = Console.ReadLine()?.Trim();
    switch (input)
    {
        case "1":
            Console.Write("Ажиллуулах алхмын тоо: ");
            if (int.TryParse(Console.ReadLine(), out int steps) && steps > 0)
            {
                Console.Write("Алхам бүрийн хооронд саатал (мс, 0=хурдан): ");
                int delayMs = int.TryParse(Console.ReadLine(), out int ms) && ms >= 0 ? ms : 0;

                for (int i = 0; i < steps; i++)
                {
                    sim.StepOnce();
                    if (delayMs > 0)
                    {
                        Console.Clear();
                        Console.Write(sim.GetSummaryReport());
                        Thread.Sleep(delayMs);
                    }
                }

                if (delayMs == 0)
                {
                    Console.Write(sim.GetSummaryReport());
                }
            }
            break;

        case "2":
            Console.Write("Машин нэмэх чиглэл (0=Хойд, 1=Зүүн, 2=Урд, 3=Баруун): ");
            if (int.TryParse(Console.ReadLine(), out int addDir) && addDir is >= 0 and <= 3)
            {
                sim.AddManualCar(addDir);
                Console.WriteLine($"{dirNames[addDir]} чиглэлд машин нэмэгдлээ.");
            }
            break;

        case "3":
            Console.Write("Шинэ ногоон гэрлийн хугацаа (сек): ");
            bool okG = int.TryParse(Console.ReadLine(), out int newGreen) && newGreen > 0;
            Console.Write("Шинэ шар гэрлийн хугацаа (сек): ");
            bool okY = int.TryParse(Console.ReadLine(), out int newYellow) && newYellow > 0;
            if (okG && okY)
            {
                sim.UpdateLightDurations(newGreen, newYellow);
                Console.WriteLine("Гэрлийн хугацаа шинэчлэгдлээ.");
            }
            break;

        case "4":
            Console.Write("Осол гарсан чиглэл (0=Хойд, 1=Зүүн, 2=Урд, 3=Баруун): ");
            if (int.TryParse(Console.ReadLine(), out int accDir) && accDir is >= 0 and <= 3)
            {
                sim.RecordAccident(accDir);
                Console.WriteLine($"{dirNames[accDir]} чиглэл түр хаагдаж, осол Stack-д бүртгэгдлээ.");
            }
            break;

        case "5":
            if (sim.ResolveLastAccident())
            {
                Console.WriteLine("Сүүлийн осол арилж, холбогдох чиглэл нээгдлээ.");
            }
            else
            {
                Console.WriteLine("Арилгах осол байхгүй (Stack хоосон).");
            }
            break;

        case "6":
            Console.Write(sim.GetSummaryReport());
            break;

        case "7":
            sim = CreateSimulationFromUser();
            Console.WriteLine("Симуляц шинээр эхэллээ.");
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Буруу сонголт.");
            break;
    }
}