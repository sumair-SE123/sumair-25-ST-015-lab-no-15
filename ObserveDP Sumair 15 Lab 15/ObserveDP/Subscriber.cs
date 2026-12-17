using System;

namespace ObserveDP
{
    // Concrete Observer
    internal class Subscriber : IObserver
    {
        private string name;

        public Subscriber(string name)
        {
            this.name = name;
        }

        public void Update(string video)
        {
            Console.WriteLine(name + " received notification: " + video);
        }
    }
}
