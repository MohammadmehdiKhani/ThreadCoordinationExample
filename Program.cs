class Program
{
    private static readonly Queue<int> _queue = new();
    private static readonly object _lock = new();

    static void Main()
    {
        var producer = new Thread(Producer);
        var consumer = new Thread(Consumer);

        producer.Start();
        consumer.Start();

        Console.ReadLine();
    }

    static void Producer()
    {
        int number = 1;

        while (true)
        {
            Thread.Sleep(1000);

            lock (_lock)
            {
                _queue.Enqueue(number);
                Console.WriteLine($"[Producer] Produced {number}");
                number++;
                Monitor.Pulse(_lock);
            }
        }
    }

    static void Consumer()
    {
        while (true)
        {
            lock (_lock)
            {
                while (_queue.Count == 0)
                {
                    Console.WriteLine("[Consumer] Queue empty -> Wait");
                    Monitor.Wait(_lock);
                    Console.WriteLine("[Consumer] Woke up and reacquired lock");
                }

                int item = _queue.Dequeue();
                Console.WriteLine($"[Consumer] Consumed {item}");
            }
        }
    }
}