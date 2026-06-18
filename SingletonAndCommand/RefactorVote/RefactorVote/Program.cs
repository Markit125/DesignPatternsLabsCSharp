public class Vote
{
    private static Vote _instance = null;
    private int _totalVotes = 0;
    private static readonly object _lock = new object();
    private Vote()
    {
    }
    public static Vote Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Vote();
                    }
                }
            }
            return _instance;
        }
    }

    public void RegisterVote()
    {
        _totalVotes += 1;
        Console.WriteLine("Registered Vote " + _totalVotes);
    }

    public int TotalVotes
    {
        get
        {
            return _totalVotes;
        }
    }
}

class Program
{
    public static void Main(string[] args)
    {
        int threadCount = 4, iterationCount = 128;
        Thread[] threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            threads[i] = new Thread(() =>
            {
                Vote vote = Vote.Instance;
                for (int j = 0; j < iterationCount; j++)
                {
                    vote.RegisterVote();
                }
            });
        }

        foreach (Thread thread in threads)
        {
            thread.Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        Console.WriteLine($"{threadCount * iterationCount} votes expected");
        Console.WriteLine($"{Vote.Instance.TotalVotes} votes actually have");
    }
}