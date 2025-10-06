

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Empieza programa");

        Thread Musica = new Thread(Musica);
        Thread Dutxa = new Thread(Dutxa);
        Thread Vestir = new Thread(Vestir);
        Thread Esmorzar = new Thread(Esmorzar);
        Thread Tiktok = new Thread(Tiktok);

        Musica.Start();
        Dutxa.Start();
        Dutxa.Join();
        Vestir.Start();
        Vestir.Join();
        Musica.Join();
        Esmorzar.Start();
        Tiktok.Start();
      
    }

    static void Musica()
    {
        for (int i = 0; i < 500; i++)
        {
            Console.WriteLine("Música");
            Thread.Sleep(100);
        }
    }

    static void Dutxa()
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine("Dutxa");
            Thread.Sleep(100);
        }
    }
    static void Vestir()
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine("Vestir");
            Thread.Sleep(100);
        }
    }

    static void Esmorzar()
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine("Esmorzar");
            Thread.Sleep(100);
        }
    }
    static void Tiktok()
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine("Tiktok");
            Thread.Sleep(100);
        }
    }
}