using System.Runtime.CompilerServices;

namespace _20260615_RPG
{
    public class Program
    {
        static void Main(string[] args)
        {
           Player player = new Player();
            Enemy enemy = new Enemy();

            while (true)
            {
                Console.WriteLine("メニュー");
                Console.WriteLine("1:攻撃");
                Console.WriteLine("2:回復");
                Console.WriteLine("3:ステータス確認");
                Console.WriteLine("0:終了");
                Console.WriteLine("----------------------");

                int num = int.Parse(Console.ReadLine());

                switch(num) 
                {
                    case 1:
                        int phit = player.Attack();
                        enemy.HP(phit);
                        Console.WriteLine($"敵に{phit}ダメージ与えた");
                        if(enemy.HP() < 1)
                        {   
                            Console.WriteLine("プレイヤーの勝利");
                            return;
                        }
                        else
                        {   
                            int ehit = enemy.Attack();
                            player.HP(ehit);
                            Console.WriteLine($"敵から{ehit}ダメージくらった");
                            if (player.HP() < 1)
                            {
                                Console.WriteLine("敗北");
                                return;
                            }
                            Console.WriteLine("----------------------");

                        }
                        break;
                    case 2:
                        player.Recovery();
                        Console.WriteLine("プレイヤーのHP10回復しました");
                        Console.WriteLine("----------------------");
                        break;
                    case 3:
                        Console.WriteLine($"【勇者 】HP:{player.HP()}");
                        Console.WriteLine($"【スライム 】HP:{enemy.HP()}");
                        Console.WriteLine("----------------------");
                        break;

                    case 0:
                        return;

                }
            }
        }
   
    }

}
