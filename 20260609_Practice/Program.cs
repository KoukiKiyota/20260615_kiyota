using System.Security.Cryptography.X509Certificates;

namespace _20260609_Practice
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Dog dog = new Dog("ポメラニアン");
            //dog.name=("ポチ");
            //dog.age = 1;
            //dog.Profile();
            DrinkStock drink = new DrinkStock();
            while (true)
            {
                Console.WriteLine("1: 在庫追加");
                Console.WriteLine("2: 在庫確認");
                Console.WriteLine("3: 合計本数表示");
                Console.WriteLine("0: 終了");
                int num = int.Parse(Console.ReadLine());
                switch (num) 
                {
                    case 1:
                        Console.WriteLine("飲み物の種類を選択");
                        Console.WriteLine("1: お茶");
                        Console.WriteLine("2: コーヒー");
                        Console.WriteLine("3: ジュース");
                        Console.WriteLine("4: 水");
                        Console.WriteLine("5: スポーツドリンク");
                        int type = int.Parse(Console.ReadLine());
                        Console.Write("追加したい本数を入力：");
                        int count = int.Parse(Console.ReadLine());
                        drink.AddDrink(type,count);

                        break;
                    case 2:
                        Console.WriteLine("在庫を確認したい飲み物の種類を選択");
                        Console.WriteLine("1: お茶");
                        Console.WriteLine("2: コーヒー");
                        Console.WriteLine("3: ジュース");
                        Console.WriteLine("4: 水");
                        Console.WriteLine("5: スポーツドリンク");
                        type = int.Parse(Console.ReadLine());
                        int drinkcount = drink.GetCount(type);
                        string drinktype = "";
                        switch (type)
                        {
                            case 1:
                                drinktype = "お茶";
                                break;
                            case 2:
                                drinktype = "コーヒー";
                                break;
                            case 3:
                                drinktype = "ジュース";
                                break;
                            case 4:
                                drinktype = "水";
                                break;
                            case 5:
                                drinktype = "スポーツドリンク";
                                break;
                        }
                        Console.WriteLine($"{ drinktype}の在庫本数は{drinkcount}本");
                        
                        break;
                    case 3:
                        int totalcount = drink.GetTotalCount();
                        Console.WriteLine($"全体の合計本数は{totalcount}本");
                        break;
                    case 0:
                        return;
                }

            }




        }

    }
}
        //    int[] Array = new int[5];
        //    for(int i = 0; i < 5; i++)
        //    {
        //        Console.Write("入力:");
        //        Array[i] = int.Parse(Console.ReadLine());
        //        Console.WriteLine($"{i + 1}回目：{Array[i]}");
        //    }
        //     int max = GetMax(Array);
        //    int min = GetMin(Array);
        //    int ave = GetAve(Array);
        //    Console.WriteLine($"最大値{max}");
        //    Console.WriteLine($"最小値{min}");
        //    Console.WriteLine($"平均値{ave}");

        //    static int GetMax(int[] values)
        //    {
        //        int max = values[0];
        //        for(int i = 1; i < values.Length; i++)
        //        {
        //            if(max < values[i])
        //            {
        //                max = values[i];
        //            }
        //        }
        //        return max;
        //    }
        //static int GetMin(int[] values)
        //    {
        //        int min = values[0];
        //        for(int i = 1; i < values.Length; i++)
        //        {
        //            if(min > values[i])
        //            {
        //                min = values[i];
        //            }
        //        }
        //        return min;
        //    }

        //    static int GetAve(int[] values)
        //    {
        //        int  ave = 0;
        //        for(int i = 0
        //            ;i < values.Length; i++)
        //        {
        //            ave += values[i];
        //        }
        //        return ave /= values.Length;
        //    }
            

            //int a = 2 , b = 3;


            //Console.WriteLine(a + b);


            //Console.WriteLine(13*17);
            //Console.Write("入力:");
            //string input = Console.ReadLine();
            //input += "\nやあ";
            //Console.WriteLine(input);

            //string s = Console.ReadLine();
            //int a = int.Parse(s);

            //int calcA = int.Parse(Console.ReadLine());
            //int calcB = int.Parse(Console.ReadLine());
            //Console.WriteLine(calcA + calcB);

            //int nen = int.Parse(Console.ReadLine());
            //int gen = 2026;
            //int day = 0;
            //for(int i = nen; i <= gen; i++)
            //{
            //    day += 365;
            //}
            //Console.WriteLine(day);
            //Console.Write("あなたは何歳？");
            //int a = int.Parse(Console.ReadLine());
            //a *= 365;
            //Console.WriteLine($"あなたが生まれて {a} 日たちました！");

            //int x = int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //if (x > y)
            //{
            //    Console.WriteLine($"x{x}はy{y}より大きい");
            //}
            //else if (x < y) {
            //    Console.WriteLine($"x{x}はy{y}より小さい");
            //}
            //else
            //{
            //    Console.WriteLine($"x{x}はy{y}と等しい");
            //}
            //int a = int.Parse(Console.ReadLine());
            //if (a % 2 == 0)
            //{
            //    Console.WriteLine($"偶数：{a}");
            //}
            //else
            //{
            //    Console.WriteLine($"奇数：{a}");
            //}
            //Console.WriteLine("好きな寿司を選んでください");
            //Console.WriteLine("1；まぐろ　２：えび　３：こはだ　４：あなご　５：いくら");

            //int a = int.Parse(Console.ReadLine());

            //switch (a)
            //{
            //    case 1: Console.WriteLine("今日のあなたはリーダー運が好調です。積極的に行動しましょう！");
            //        break;


            //    case 2: Console.WriteLine("周囲との協力が運気アップの鍵です。困ったときは相談してみましょう！");
            //        break;

            //    case 3:
            //        Console.WriteLine("新しい知識を身につけるのに最適な一日です。");
            //        break;

            //    case 4:
            //        Console.WriteLine("焦らずゆっくり進めることで良い結果につながります。");
            //        break;

            //    case 5:
            //        Console.WriteLine("思わぬ幸運が舞い込むかもしれません。チャンスを逃さないようにしましょう！");
            //        break;
            //}
            //Console.Write("月を入力：");
            //int y = int.Parse(Console.ReadLine());

            //switch (y)
            //{
            //    case 2:
            //        Console.WriteLine("28日");
            //        break;

            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        Console.WriteLine("31日");
            //        break;

            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        Console.WriteLine("30日");
            //        break;

            //    default:
            //        Console.WriteLine("入力が間違っています");
            //        break;

            //}
            //Console.Write("x:");
            //int x = int.Parse(Console.ReadLine());
            //Console.Write("y:");
            //int y = int.Parse(Console.ReadLine());

            //if(x < y && x % 2 == 0 && y % 2 == 0)
            //{
            //    Console.WriteLine("x は y より小さく、かつ、x と y は共に偶数である。");
            //}

            //if(x == y && x < 0)
            //{
            //    Console.WriteLine("x と y は等しく、かつ、負の数である。");
            //}

            //if(x < y || x % 2 == 0){
            //    Console.WriteLine("x は y より小さい、または、x は偶数である。");
            //}

            //if(x <= 10 || x >= 100 && y >= 10 && y <= 100)
            //{
            //    Console.WriteLine("x は 10 以下または 100 以上で、かつ、y は 10 以上かつ 100 以下である。");
            //}

            //if (x < 0 && y < 0 || x > 0 && y > 0)
            //{
            //    Console.WriteLine("x も y も負の数である、ではない。（ x も y も負の数である、の否定）");
            //}

            //    int a = 10, b = 10;
            //    int num = Calc3(a, b);
            //    Console.WriteLine(num);



            //}
            //static int Calc(int x, int y)
            //{
            //    return x + y;
            //}

            //static int Calc2(int x)
            //{
            //    return x * x;
            //}

            //static int Calc3(int x, int y)
            //{
            //    return (x + y) / 2;
            //}

            //static int Calc4(int x, int y)
            //{
            //    if (x > y)
            //    {
            //        return x;
            //    }
            //    else
            //    {
            //        return y;
            //    }

            //}