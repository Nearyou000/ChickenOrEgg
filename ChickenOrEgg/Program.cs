class MainClass
{
    public static void Main(string[] args)
    {
        Threads chicken = new Threads("Курица", 0);
        Threads egg = new Threads("Яйцо", 0);

        chicken.Start();
        egg.Start();

        chicken.thread.Join();
        egg.thread.Join();

        string lastMessage = Threads.GetLastMessage();
        Console.WriteLine($"\nПобедитель: {lastMessage}!");
    }
}
public class Threads
{
    private int maxCountMessage = 0;
    public Thread thread;
    private static readonly object lockObject = new object();
    private static Threads chicken;
    private static Threads egg;
    private static string lastMessage = "";

    public Threads(string threadName, int threadPriority)
    {
        thread = new Thread(Run);
        thread.Name = threadName;
        thread.Priority = (ThreadPriority)threadPriority;
    }
    public void Start()
    {
        thread?.Start();
    }
    public void Run()
    {
        if (thread.Name == "Яйцо")
        {
            egg = this;
        }
        else
        {
            chicken = this;
        }

        while (maxCountMessage < 20)
        {
            lock (lockObject)
            {
                maxCountMessage++;
                lastMessage = thread.Name;
                Console.WriteLine(thread.Name);
                ChangePriority();
            }
            Thread.Sleep(100);
        }
    }
    private void ChangePriority()
    {
        int different = chicken.maxCountMessage - egg.maxCountMessage;
        if (Math.Abs(different) >= 3)
        {
            Threads leader;
            if (different > 0)
            {
                leader = chicken;
            }
            else
            {
                leader = egg;
            }

            Threads loser;
            if (different < 0)
            {
                loser = egg;
            }
            else
            {
                loser = chicken;
            }

            loser.thread.Priority = ThreadPriority.Highest;
            leader.thread.Priority = ThreadPriority.Lowest;
            Console.WriteLine($"{loser.thread.Name} отстает. Приоритет увеличен.");
        }

        else if (Math.Abs(different) <= 1)
        {
            chicken.thread.Priority = ThreadPriority.Normal;
            egg.thread.Priority = ThreadPriority.Normal;
        }
    }
    public static string GetLastMessage()
    {
        return lastMessage;
    }
}