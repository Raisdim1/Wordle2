using System;
using System.Linq;

namespace Wordle.Models
{
    public static class DbInitializer
    {
        public static void Initialize(WordleContext context)
        {
            context.Database.EnsureCreated();

            if (context.Words.Any()) return;

            var words = new Word[]
            {
                new Word { Letters = "apple", Length = 5 },
                new Word { Letters = "brick", Length = 5 },
                new Word { Letters = "crane", Length = 5 },
                new Word { Letters = "drink", Length = 5 },
                new Word { Letters = "eagle", Length = 5 },
                new Word { Letters = "flame", Length = 5 },
                new Word { Letters = "grape", Length = 5 },
                new Word { Letters = "house", Length = 5 },
                new Word { Letters = "input", Length = 5 },
                new Word { Letters = "jolly", Length = 5 }
            };

            foreach (var w in words)
                context.Words.Add(w);

            context.SaveChanges();
        }
    }
}
