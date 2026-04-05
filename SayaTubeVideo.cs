using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodule6_103082400002
{
    internal class SayaTubeVideo
    {
     
    private int id;
        private string title;
        private int playCount;

        public SayaTubeVideo(string title)
        {
            Random rand = new Random();
            this.id = rand.Next(10000, 99999); // 5 digit random
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int increment)
        {
            playCount += increment;
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Play Count: {playCount}");
        }
    }
}

