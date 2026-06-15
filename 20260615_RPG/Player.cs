using System;
using System.Collections.Generic;
using System.Text;

namespace _20260615_RPG
{
    public class Player
    {
        /// <summary>名前</summary>
        private string name = "勇者";
        /// <summary>体力</summary>
        private int hp = 100;
        /// <summary>攻撃力</summary>
        private int Power = 20;
    
        public int Attack()
        {   
            
            Random rmd = new Random();
            int cr = rmd.Next(1, 10);
            int hit = 0;

            if(cr == 1)
            {
                hit = rmd.Next(1, Power)*2;
            }
            hit = rmd.Next(1, Power);



            return hit;
        }
        public int HP()
        {
            return hp;
        }
        public int HP(int attack)
        {
            return hp -= attack;
        }
        public void Recovery()
        {
            hp += 10;
        }
        
    }
}
