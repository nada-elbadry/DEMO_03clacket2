using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO_03.Inhertance
{
    internal class Parent
    {
        //        // to apply encapsulation
        //        //1. make all private
        //        //2. make fist char of  varaible small
        //        #region Attributes
        //        //private int x;
        //        //private int y;
        //        #endregion

        //        #region Propirets
        //        /*
        //        **Full Propirets**
        //        public int X { get { return x; } set { x = value; } }
        //        public int Y { get { return y; } set { y = value; } }
        //        */

        //        //**Autommactic Propirets **
        //        public int X { get; set; }
        //        public int Y { get; set; }


        //        #endregion

        //        #region Constractour
        //        public Parent(int x, int y)
        //        {
        //            X = x;
        //            Y = y;
        //        }

        //        //public Parent()
        //        //{

        //        //}
        //        #endregion

        //        #region Functions

        //        //If I want to override any method that I inherit, the parent must allow me to do so.
        //        //add virtual after acsses Modifer
        //        public virtual int Porduct()
        //        {
        //            return X*Y;
        //        }

        //        public override string ToString()
        //        {
        //            return $"X = {X} , Y = {Y} ";
        //        }

        //        public void MyFunc()
        //        {
        //            Console.WriteLine("Iam Paent");
        //        }
        //        #endregion

    }
}
