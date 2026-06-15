using System;
using System.Collections.Generic;
using System.Text;

namespace Animal277
{
    
    class Bird : Animal,IPlayble
    {
        public override string Species { get; } = "Bird";
        public Bird(string name, int age)
            : base(name, age)
        {
        }

        public override void Speak()
        {
            Console.WriteLine($"コケッ");
        }
        public void Fly()
        {
            Console.WriteLine($"ばさばさ");
        }
        protected override void MoveCore()
        {
            Console.WriteLine("tori移動");
        }
        public void Play()
        {
            Console.WriteLine("羽ばたいて遊ぶ");
        }
    }

}
