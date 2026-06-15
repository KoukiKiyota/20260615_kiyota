using System;
using System.Collections.Generic;
using System.Text;

namespace Animal277
{
    abstract class Animal 
    {
        public string Name { get; }
        public int Age { get; }

        public Animal( string name, int age)
        {
            
            Name = name;
            Age = age;
        }

        //public override string ToString()
        //{
        //    return $"名前: {Name}, 年齢: {Age}";
        //}
        public void ShowProfile()
        {
            Console.WriteLine($"名前：{Name}年齢：{Age}歳");
        }

        public abstract void Speak();

        public virtual void Walk()
        {
            Console.WriteLine("のそのそ歩く");
        }
        public void Walk(int steps)
        {
            Console.WriteLine("1歩歩いた");
        }
        public virtual string Species { get; }

        public void ShowKind()
        {
            Console.WriteLine("動物");
        }
        protected abstract void MoveCore();
        public void DoDaily()
        {
            ShowProfile();
            Speak();
            MoveCore();

        }

       
    }
}
