using System;
using System.Collections.Generic;
using System.Text;

namespace _20260615_RPG
{
    public class Enemy
    {
        private string name = "スライム";
        private int hp = 50;
        private int Power = 10;

        Random rnd = new Random();

            
            

        public int Attack()
        {
            Random rmd = new Random();

            return rmd.Next(1,Power);
        }
        public int HP()
        {
            return hp;
        }
        public int HP(int attack) 
        {
            return hp -= attack;
        }
        
        public void EnemyRandom()
        {
            Random rnd = new Random();
            
            switch(rnd.Next(1, 3))
            {
                case 1:
                    name = "スライム";
                    hp = 50;
                    Power = 10;
                    break;
                case 2:
                    name = "ゴブリン";
                    hp = 70;
                    Power = 15;
                    break;
                case 3:
                    name = "オーク";
                    hp = 100;
                    Power = 20;
                    break;
            }
        }
        
    }
}
