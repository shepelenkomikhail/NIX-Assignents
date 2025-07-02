namespace SpacePractice.Satellites;

public class Satellite
{
    private string _name;
    private Random _random = new Random();

    public Satellite(string name)
    {
        _name = name;
    }

    public void SendMessages(string[] messages)
    {
        foreach (var message in messages)
        {
            Console.WriteLine(message);
            Thread.Sleep(_random.Next(2000));
        }
    }

    public async Task SendMessagesAsync(string[] messages)
    {
        foreach (var message in messages)
        {
            Console.WriteLine(message);
            await Task.Delay(_random.Next(2000));
        }
    }
}