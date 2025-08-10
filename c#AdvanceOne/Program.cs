namespace c_AdvanceOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Genarics
            ////C# Feature  2005 c# 2.0
            ////Before 2005 Class object 

            #region EX01SWAP
            ////SWAP
            //int A = 4; int B=5;
            //Console.WriteLine($"A:{A}");
            //Console.WriteLine($"B:{B}");
            //Console.WriteLine("*****************After SWAP******************");
            //Helper.SWAP(ref A, ref B);  //passing by ref
            //Console.WriteLine($"A:{A}");
            //Console.WriteLine($"B:{B}");

            //double L=1.5, K=2.5;
            //Console.WriteLine($"L:{L}");
            //Console.WriteLine($"K:{K}");
            //Console.WriteLine("*****************After SWAP******************");
            //Helper.SWAP(ref L, ref K);  
            //Console.WriteLine($"A:{L}");
            //Console.WriteLine($"B:{K}");

            //point : X,Y
            //Point p01= new Point(1,1);
            //Point p02= new Point(2,2);
            //Console.WriteLine($"P01:{p01}");
            //Console.WriteLine($"P02:{p02}");
            //Console.WriteLine("*****************After SWAP******************");
            //Helper.SWAP(ref p01, ref p02);  
            //Console.WriteLine($"P01:{p01}");
            //Console.WriteLine($"P02:{p02}");
            //==================================================================================//
            ////SWAP
            //int A = 4; int B = 5;
            //Console.WriteLine($"A:{A}");
            //Console.WriteLine($"B:{B}");
            //Console.WriteLine("*****************After SWAP******************");
            //Helper.SWAP(ref A, ref B);  //passing by ref
            //Console.WriteLine($"A:{A}");
            //Console.WriteLine($"B:{B}");

            //double L = 1.5, K = 2.5;
            //Console.WriteLine($"L:{L}");
            //Console.WriteLine($"K:{K}");
            //Console.WriteLine("*****************After SWAP******************");
            //Helper.SWAP(ref L, ref K);
            //Console.WriteLine($"A:{L}");
            //Console.WriteLine($"B:{K}");

            //Point: X,Y
            //Point p01 = new Point(1, 1);
            //    Point p02 = new Point(2, 2);
            //    Console.WriteLine($"P01:{p01}");
            //    Console.WriteLine($"P02:{p02}");
            //    Console.WriteLine("*****************After SWAP******************");
            //    Helper.SWAP(ref p01, ref p02);
            //    Console.WriteLine($"P01:{p01}");
            //    Console.WriteLine($"P02:{p02}");
            #endregion

            #region EX02LinerSearch
            //Linear Search
            //4 7 9 10 1 2 3 5 12 -1 -13  11
            //index

            //    int[] Numbers = { 8, 7, 6, 1, 2, 3, 4, 5, 6, 12, -1, 13, 9 };
            //int index=Helper.LinerSearch(Numbers, 5);
            //    Console.WriteLine( $"index :{index}");


            //    Employee E01 = new Employee() { ID=1,Name="Ahmed",Salary=12000,Age=31};
            //    Employee E02 = new Employee() { ID=2,Name="Ali",Salary=11000,Age=34};
            //    Employee E03 = new Employee() { ID=3,Name="Omar",Salary=13000,Age=32};
            //    Employee E04 = new Employee() { ID=4,Name="Mona",Salary=19000,Age=29};
            //    Employee[]employees = { E01, E02, E03, E04 };
            //    int Index=Helper.LinerSearch(employees, E01);
            //    Console.WriteLine($"Endex:{Index}");
            #endregion

            #region EqUality in Class or Struct
            //EqUality in Class or Struct
            //Equals
            //'class'  Has equals Function which inherited from Object Clas-->Compare Reference
            //'Struct' Has equals Function which inherited from Object Clas-->Compare Data
            //struct Don't have implementation for the  == operator
            //Employee E01 = new Employee() { ID = 1, Name = "Ahmed", Salary = 12000, Age = 31 };
            //Employee E02 = new Employee() { ID = 1, Name = "Ahmed", Salary = 12000, Age = 31 };
            //Employee E02 = new Employee() { ID = 2, Name = "Ali", Salary = 13000, Age = 30 };
            //if (E01.Equals(E02))
            //    Console.WriteLine("E01 and E02 are equal");
            //else
            //    Console.WriteLine("E01 and E02 are not equal");
            //Console.WriteLine(E01.GetHashCode());
            //Console.WriteLine(E02.GetHashCode());

            //if (E01 == E02)
            //    Console.WriteLine("E01 and E02 are equal");
            //else
            //    Console.WriteLine("E01 and E02 are not equal");
            //Console.WriteLine(E01.GetHashCode());
            //Console.WriteLine(E02.GetHashCode());
            #endregion



            #region bubble sort
            //  2,3,9,8,7,6,5,41,12, -1,0
            ////sorting :bubble sort
            // int[] Numbers = { 2, 3, 9, 8, 7, 6, 5, 41, 12, -1, 0 };
            // Helper.PrinArray(Numbers);
            // Console.WriteLine();
            // Helper.BubbleSort(Numbers); //sorting accending 
            // Helper.PrinArray(Numbers);


            //Point[] points =
            //{
            //    new Point(6,6),
            //    new Point(3,3),
            //    new Point(1,1),
            //    new Point(4,4),
            //    new Point(5,5),
            //    new Point(2,2)

            //};
            //Helper.PrinArray(points);
            //Console.WriteLine();
            //Helper.BubbleSort(points);
            //Helper.PrinArray(points);

            //IComparrabe :CompareTo
            //int
            //+ :Caller > Parameter
            //- :Caller < Parameter
            //0 :Caller= Parameter
            #endregion
            // Point p01 = new Point(6, 6);
            // Point p02 = new Point(3, 3);
            // if (p01.CompareTo(p02) > 0)
            // {
            //     Console.WriteLine($"{p01} is greater than {p02}");
            // }
            //else 
            // {
            //     Console.WriteLine($"{p01} is less than {p02}");
            // }

            // Built -in interface Generic IEqualityComparer

            // Employee E01 = new Employee() { ID = 1, Name = "Ahmed", Salary = 11000, Age = 31 };
            //Employee E02 = new Employee() { ID = 3, Name = "Mohamed", Salary = 12000, Age = 27};
            //Employee E03 = new Employee() { ID = 2, Name = "Ali", Salary = 13000, Age = 30 };
            //Employee[]Employees = { E01, E02, E03 };
            //int Index = Helper.LinerSearch(Employees, E02);
            //Console.WriteLine($"Index{Index}");
        }
    }
}
