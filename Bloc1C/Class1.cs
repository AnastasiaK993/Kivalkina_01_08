using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloc1C
{
    public class Class1
    {

       
        public double rost;
        public int vozrast;
        public int ves;
        public double Q;

        public Class1 (double rost_,int vozrast_,int ves_)
        {
            this.rost = rost_;
            this.vozrast = vozrast_;
            this.ves = ves_;
            this.Q = (rost * 1.8) - 
                (vozrast * 4.7) + (ves * 9.6) + 1255;
        }

     static public bool isValid (string rost_, string vozrast_, string ves_)
        {


            return true;
        }
        static public List<Class1> listclass1 = new List<Class1>();

        public void Add_to_list ()
        {
            listclass1.Add(this);
        }
      static  public void RemoveAt (int i)
        {
            listclass1.RemoveAt(i);
        }
 


    }
}
