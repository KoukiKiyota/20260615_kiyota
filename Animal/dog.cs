using Animal277;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using System.Xml.Linq;

namespace Animal277
{

    class Dog : Animal,IPlayble
    {
        public override string Species { get; } = "Dog";
        public Dog(string name, int age)
            : base(name, age)
        {
        }

        public override void Speak()
        {
            Console.WriteLine($"ワン");
        }

        public override void Walk()
        {
            Console.WriteLine("尻尾を振りながら歩く");
        }

        public void Run()
        {
            Console.WriteLine("トコトコ");


        }
        protected override void MoveCore()
        {
            Console.WriteLine("犬移動");
        }
        public void Play()
        {
            Console.WriteLine("ボール遊び");
        }


    }
}

