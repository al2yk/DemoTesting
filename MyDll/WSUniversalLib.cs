using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForProduct(int productType,int materialType,int count,float width,float length)
        {
            if (count <= 0)
            {
                Console.WriteLine("Количество не может быть меньше ноль\n");
                return -2;
            }
            if (width <= 0)
            {
                Console.WriteLine("Ширина не может быть меньше ноль\n");
                return -3;
            }
            if (length <= 0)
            {
                Console.WriteLine("Длина не может быть меньше ноль\n");
                return -4;
            }
            double typeP;
            double typeM;
            switch (productType)
            {
                case 1:
                    typeP = 1.1;
                    break;
                case 2:
                    typeP = 2.5;
                    break;
                case 3:
                    typeP = 8.43;
                    break;
                default:
                    Console.WriteLine("Такого типа продукта не существует\n");
                    return -1;
            };
            switch (materialType)
            {
                case 1:
                    typeM = 0.3/100;
                    break;
                case 2:
                    typeM = 0.12/100;
                    break;
                default:
                    Console.WriteLine("Такого типа материала не существует\n");
                    return -1;
            }
            ;
            double temp = count * width * length * typeP;
            double x = temp * typeM;
            return (int)Math.Round(x + temp);
        }
    }
}
