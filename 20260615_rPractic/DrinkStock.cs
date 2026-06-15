using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace _20260615_rPractic
{
    public class DrinkStock
    {
        private int tea = 0;
        private int coffee = 0;
        private int juice = 0;
        private int water = 0;
        private int sports = 0;

        public void AddDrink(int Dtype , int Count)
        {
            switch (Dtype) 
            {
                case 1:
                    tea += Count;
                    break;

                case 2:
                    coffee += Count;
                    break;

                case 3:
                    juice += Count;
                    break;

                case 4:
                    water += Count;
                    break;

                case 5:
                    sports += Count;
                    break;
            }
        }

        public int GetCount(int Dtype) 
        {   
            switch(Dtype) 
            {
                case 1:
                    return tea;
                    
                case 2:
                    return coffee;
                    
                case 3:
                    return juice;
                    
                case 4:
                    return water;
                    
                case 5:
                    return sports;
                default:
                    return 0;

            }
        }

        public int GetTotalCount()
        {
            return tea + coffee + juice + water + sports;
        }

        public void menu()
        {
            Console.WriteLine("確認したい飲み物の種類を選択");
            Console.WriteLine("1:お茶");
            Console.WriteLine("2:コーヒー");
            Console.WriteLine("3:ジュース");
            Console.WriteLine("4:水");
            Console.WriteLine("5:スポーツドリンク");
        }
        public string menu2(int type)
        {
            
            switch (type)
            {
                case 1:
                    return "お茶";
                   

                case 2:
                    return "コーヒー";
                   

                case 3:
                    return "ジュース";
                  

                case 4:
                    return "水";
                    

                case 5:
                    return  "スポーツドリンク";
                    
                default:
                    return "";

            }
           
        }


    }
}
