namespace OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1 : Object Copying

            // a)
            Console.WriteLine("Both variables refer to the same object in memory.");

            // b)
            Console.WriteLine(" No it only copies the reference, not the object.");

            // c)
            Console.WriteLine("Copying the object’s reference means both variables point to the same object. Copying the object creates a new separate object.");

            #endregion

            #region Q2 : Shallow vs Deep Copy

            // a)
            Console.WriteLine("A Shallow Copy copies the object, but reference-type members still point to the same objects.");

            // b)
            Console.WriteLine("A Deep Copy creates a new object and also copies its referenced objects.");

            // c)
            Console.WriteLine("Reference-type members point to the same objects.");

            // d)
            Console.WriteLine("Reference-type members point to new separate objects.");

            // e)
            Console.WriteLine("When you need to modify the copied object without affecting the original object.");

            #endregion

            #region Q3 : Static Members

            // a)
            Console.WriteLine("static field belongs to the class and is shared by all objects. An instance field belongs to each object separately.");

            // b)
            Console.WriteLine("static method belongs to the class. It cannot directly access instance members.\r\n");

            // c)
            Console.WriteLine("A static constructor initializes static members. It runs automatically once, before the class is first used.");

            // d)
            Console.WriteLine("static class contains only static members. You cannot create an object from a static class.\r\n");
            #endregion

            #region Q4 : Extension Method
            // a) 
            Console.WriteLine(" An extension method adds a new method to an existing type without changing its original code.");

            // b)
            Console.WriteLine("The first parameter must use the this keyword.");

            // c)
            Console.WriteLine("It must be declared inside a static class.");

            // d)
            Console.WriteLine("No, it cant directly access private members.");

            #endregion

            #region Q5 : Partial Classes & Methods

            // a) 
            Console.WriteLine("partial class allows one class to be divided into multiple files");

            // b)
            Console.WriteLine("To organize large code and make it easier to manage.");

            // c)
            Console.WriteLine(" partial method is a method whose declaration and implementation can be written in different parts of a partial class.");

            // d)
            Console.WriteLine("If it has no implementation, it is removed by the compiler, for partial methods that allow no implementation.");

            #endregion
        }
    }
}

