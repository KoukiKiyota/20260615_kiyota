using _20260615_rPractic;

namespace _20260615_rPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
           DrinkStock drinkstock = new DrinkStock();

            while (true)
            {
                Console.WriteLine("1: 在庫追加");
                Console.WriteLine("2: 在庫確認");
                Console.WriteLine("3: 合計本数表示");
                Console.WriteLine("0: 終了");

                int n = int.Parse(Console.ReadLine());

                switch (n)
                {
                    case 1:
                        drinkstock.menu();
                        int dtype = int.Parse(Console.ReadLine());
                        Console.WriteLine("追加したい本数を入力");
                        int dcount = int.Parse(Console.ReadLine());
                        drinkstock.AddDrink(dtype, dcount);
                        string j =  drinkstock.menu2(dtype);
                         Console.WriteLine($"{j}に{dcount}本追加");

                        break;
                    case 2:
                        drinkstock.menu();
                        int Dtype = int.Parse(Console.ReadLine());
                        int drt = drinkstock.GetCount(Dtype);
                        string i = drinkstock.menu2(Dtype);
                        switch (Dtype)
                        {
                            case 1:
                                i = "お茶";
                                break;

                            case 2:
                                i = "コーヒー";
                                break;

                            case 3:
                                i = "ジュース";
                                break;

                            case 4:
                                i = "水";
                                break;

                            case 5:
                                i = "スポーツドリンク";
                                break;
                        }
                        Console.WriteLine($"{i}残{drt}本");
                        break;
                    case 3:
                        Console.WriteLine($"合計{drinkstock.GetTotalCount()}本");
                
                break;
                    case 0:
                        return;
                }
            }

        

        }
    }

}
