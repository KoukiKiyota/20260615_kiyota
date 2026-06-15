using System;
using System.Collections.Generic;
using System.Text;

namespace _20260609_Practice
{
    public class DrinkStock
    {
        private int tea = 0;
        private int coffe = 0;
        private int juice = 0;
        private int woter = 0;
        private int sportsdrink = 0;
        
        
        


        public void AddDrink(int drinktype , int count)
        {
            switch (drinktype) 
            {
                case 1:
                    tea += count;
                    break;
                case 2: 
                    coffe += count;
                    break;
                case 3: 
                    juice += count;
                    break;
                case 4:
                    woter += count;
                    break;
                case 5:
                    sportsdrink += count;
                    break;
            }

        }
        public int GetCount(int drinktype)
        {       
            int count = 0;
            switch (drinktype)
            {
                case 1:
                    count = tea;
                    break;
                case 2:
                    count = coffe;
                    break;
                case 3:
                    count = juice;
                    break;
                case 4:
                    count = woter;
                    break;
                case 5:
                    count = sportsdrink;
                    break;
            } return count;
        }
        public int GetTotalCount()
        {
            return tea + coffe + juice + woter + sportsdrink;
        }


}
}
