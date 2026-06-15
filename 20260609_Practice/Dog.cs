using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace _20260609_Practice
{
    public class Dog
    {
        public string name;
        public int age;
        private string dogtype;

        public Dog(string s)
        {
            dogtype = s;
        }
        public void Profile()
        {
            Console.WriteLine($"犬種は{dogtype}です。名前は{name}です。としは{age}さいです。");

        }
    }
}
