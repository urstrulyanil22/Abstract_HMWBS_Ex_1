using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_HMWBS_Ex_1
{
  
    abstract class HMWBS
    {
        public void BillDetails()
        {
            Console.WriteLine("HMWBS Bill Generated");
        }    
        public abstract void GetBill(double units);
    }

   
    class ResidentialCustomers : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 7;
            Console.WriteLine("Residential Customer Bill is : " + bill);
        }
    }

  
    class CommercialCustomers : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 10;
            Console.WriteLine("Commercial Customer Bill is : " + bill);
        }
    }
    class AgriculturalCustomer : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = 0;
            Console.WriteLine("Agricultural Customer Bill is : " + bill);
        }
    }

   
    class IndustryCustomers : HMWBS
    {
        public override void GetBill(double units)
        {
            double bill = units * 15;
            Console.WriteLine("Industry Customer Bill is : " + bill);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            HMWBS obj = new ResidentialCustomers();
            obj.BillDetails();
            Console.WriteLine("Enter Number Of Units Consumed:");
            double unit = Convert.ToDouble(Console.ReadLine());

            

     
            obj = new ResidentialCustomers();
            obj.BillDetails();
            obj.GetBill(unit);

       
            obj = new CommercialCustomers();
            obj.GetBill(unit);

        
            obj = new IndustryCustomers();
            obj.GetBill(unit);

          
            obj = new AgriculturalCustomer();
            obj.GetBill(unit);

            Console.ReadLine();
        }
    }
}
