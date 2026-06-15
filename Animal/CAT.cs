using System;
using System.Collections.Generic;
using System.Text;

namespace Animal277
{

    class Cat : Animal,IPlayble
    {
        public override string Species { get; } = "Cat";
        public Cat(string name, int age)
            : base(name, age)
        {
        }

        public override void Speak()
        {
            Console.WriteLine("にゃ");
        }
        public new void ShowKind()
        {
            Console.WriteLine("猫です");
        }
        protected override void MoveCore()
        {
            Console.WriteLine("猫移動");
        }
        public void Play()
        {
            Console.WriteLine("じゃれる");
        }

    }





}
