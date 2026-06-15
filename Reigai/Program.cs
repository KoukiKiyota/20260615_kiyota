namespace Reigai
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
            int a = 4, b = 0;
            try
            {
                a /= b;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("0で除算出来ません");
            }
            int[] idx = { a, b };
            try
            {
                Console.WriteLine(idx[2]);
            }catch(IndexOutOfRangeException) 
            {
                Console.WriteLine("配列の範囲外のインデックスです");

            }







        }   
    }
}
