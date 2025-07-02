namespace SpacePractice.Satellites;

public class Program
{
    // static async Task Main(string[] args)
    // {
    //     Satellite satellite = new Satellite("S-1");
    //     Satellite satellite1 = new Satellite("S-2");
    //     
    //     Thread th1 = new Thread(() => satellite.SendMessages(new string[]{"message1", "message2"}));
    //     Thread th2 = new Thread(() => satellite1.SendMessages(new string[]{"message3", "message4"}));
    //     
    //     th1.Start();
    //     th2.Start();
    //     
    //     th1.Join();
    //     th2.Join();
    //     
    //     Console.WriteLine("---------------- Threads finished ----------------");
    //     
    //     await satellite.SendMessagesAsync(new string[]{"message1", "message2"});
    //     await satellite1.SendMessagesAsync(new string[]{"message3", "message4"});
    // }
}