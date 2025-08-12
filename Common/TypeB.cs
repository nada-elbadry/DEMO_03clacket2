using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeB : TypeA
    {
        #region Constractour
        // to accsess in the same scope
        public TypeB()
        {

            #region Without Inheritance
            //TypeA typeA = new TypeA();

            //  typeA.A = 1; // ERROR BEACUSE private
            //  typeA.B = 2; // DONE BEACUSE internal
            //  typeA.C = 2; // DONE BEACUSE public

            //  typeA.X = 2; // ERROR BEACUSE private protected 
            //  typeA.Y = 2; // ERROR BEACUSE protected 
            //  typeA.Z = 2;  // DONE BEACUSE protected interna  
            #endregion

            #region With Inheritance
            //A = 10; // Invalid - [Not Inheritanced]
            //B = 20; // Valid Beacuse its Internal
            //C = 30; // Valid Beacuse its Public

            //X = 30; // Valid Because Private Protected => and become "private" // grant the x Inheritance one time only 
            //Y = 40; // Valid Because Protected =>  and become "private" // grant the x Inheritance one time only 
            //Z = 50; // Valid Because Protected internal   =>  =>  and become "internal" // grant the x Inheritance more than one time 

            #endregion

        }
        #endregion
    }
    
}
