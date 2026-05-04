using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    class Movie
    {
        public string name;
        public string genre;
        public Movie(string name,string genre)
        {
            this.name = name;
            this.genre = genre;
        }
        
        public void ShowMovie()
        {
            Console.WriteLine("Now showing:" + this.name);
            Console.WriteLine("Genre:" + this.genre);

        }
    }
     class ParameterizedConstructor
    {
        static void Main()
        {
            Movie movie1 = new Movie("Hera Pheri","Comedy");
            movie1.ShowMovie();
        }
    }
}
