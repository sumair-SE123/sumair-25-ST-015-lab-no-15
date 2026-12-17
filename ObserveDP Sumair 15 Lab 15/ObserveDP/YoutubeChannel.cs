using System;
using System.Collections.Generic;

namespace ObserveDP
{
    // Subject
    internal class YoutubeChannel
    {
        private List<IObserver> subscribers = new();

        public void Subscribe(IObserver observer)
        {
            subscribers.Add(observer);
        }

        public void UploadVideo(string video)
        {
            Console.WriteLine("New Video: " + video);
            foreach (var subscriber in subscribers)
            {
                subscriber.Update(video);
            }
        }
    }
}
