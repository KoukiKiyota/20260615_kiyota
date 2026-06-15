using System.Drawing;

namespace Student
{
    public class Program
    {
        public struct Point
        {
            public int x = 0;
            public int y = 0;
            public Point(int xz, int yz)
            {
                x = xz;
                y = yz;
            }
            public void ShowPoint()
            {
                Console.WriteLine($"{x}{y}");
            }
        }
        enum Season { Spring, Summer, Autumn, Winter }

        static void Main()
        {
            Point p = new Point(5,10);
            p.ShowPoint();


           // Console.Write("0～3の数値を入力：");
           //int ss = int.Parse(Console.ReadLine());

           //Season sm = (Season)ss;
            

           // Console.WriteLine(sm);



        }
    }
}