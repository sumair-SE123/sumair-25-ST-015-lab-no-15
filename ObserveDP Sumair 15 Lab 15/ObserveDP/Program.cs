namespace ObserveDP
{
    // Main Program
    internal class Program
    {
        private static void Main(string[] args)
        {
            YoutubeChannel channel = new YoutubeChannel();

            IObserver user1 = new Subscriber("Umar");
            IObserver user2 = new Subscriber("Ali");
            IObserver user3 = new Subscriber("Ahmed");

            // Subscribe users
            channel.Subscribe(user1);
            channel.Subscribe(user2);
            channel.Subscribe(user3);

            // Upload video
            channel.UploadVideo("Observer Pattern in C#");
        }
    }
}
