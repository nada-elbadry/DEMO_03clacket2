using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeC : TypeB
    {
        public TypeC()
        {
            //// to accsess in the same scope
            //A = 1; // Because its private  
            //B = 2;  
            //C = 3;  

            //X = 4;  
            //Y = 5;  
            //Z = 5;  
        }

        public void Test()
        {
            //TypeB typeB = new TypeB();

            //typeB.B = 10;
            //typeB.C = 20;

            //typeB.X = 15; 
            //typeB.Y = 15; 
            //typeB.Z = 15; 


        }
    }
}
//يارب انا تعبت من جيت هوب ده