namespace Dentak
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("電卓");
            int calc1 = 0, calc2 = 0, num = 0, enzan = 0; ;
            try
            {
                Console.Write("一つ目の数値を入力：");
                calc1 = int.Parse(Console.ReadLine());

                Console.WriteLine("数字を入力");


                Console.WriteLine("演算子を入力：");
                Console.WriteLine("1：+");
                Console.WriteLine("2：-");
                Console.WriteLine("3：×");
                Console.WriteLine("4：÷");
                string moji = "";
                enzan = int.Parse(Console.ReadLine());
                if (enzan < 1 || 4 < enzan)
                {
                    
                    
                    Console.WriteLine("不正な入力です");
                    throw new ArgumentException();

                }
                Console.Write("二つ目の数値を入力：");
                calc2 = int.Parse(Console.ReadLine());



                switch (enzan)
                {
                    case 1:
                        num = calc1 + calc2;
                        moji += "+";
                        break;
                    case 2:
                        num = calc1 - calc2;
                        moji += "-";
                        break;
                    case 3:
                        num = calc1 * calc2;
                        moji += "×";
                        break;
                    case 4:
                        num = calc1 / calc2;
                        moji += "÷";
                        break;
                }

                Console.WriteLine($"式：{calc1}{moji}{calc2}={num}");



            
            }
            catch (FormatException ex)
            {
                Console.WriteLine("数値を入力してください");
            }

            catch(DivideByZeroException ex)
            {
                Console.WriteLine("0では除算できません");
            }
            
                
            }
    
}
}



