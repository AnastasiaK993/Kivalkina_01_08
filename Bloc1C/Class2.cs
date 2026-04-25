using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloc1C
{
    public class Class2 :Class1 
    {
      public  string P;
        public double Qp;


        public Class2 (string P_, double rost_, int vozrast_, int ves_):base(rost_, vozrast_, ves_)
        {
            this.rost = rost_;
            this.vozrast = vozrast_;
            this.ves = ves_;
            this.Q = (rost_ * 1.8) -
                (vozrast_ * 4.7) + (ves_ * 9.6) + 1255;
            if (P_ == "fit")
            {
                this.Qp = Q - 600;
            }
            else
            {
                this.Qp = Q + 900;
            }

        }


        static public void RemoveAt (int i, int j)
        {
            while (i + i <= j)
            {
                listclass1.RemoveAt(i);
            }

        }

        static public double sred_vel (double sr)
        {
            return sr / listclass1.Count;
        }
        static public double sred_vel (double sr, int count)
        {
            return sr / count;
        }
        public string vivod ()
        {
            return $"рост{rost},возраст{vozrast},вес тела{ves},Q{Q},P{P},Qp{Qp}";
        }

    }
}
