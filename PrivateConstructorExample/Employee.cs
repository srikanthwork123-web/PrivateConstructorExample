using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PrivateConstructorExample
{
    internal class Employee
    {
        public int employeeId;
        public String employeeName;
        public int employeeAge;
        public static string companyname;//it's a static varaible .
        private Employee()//THIS IS USERDEFINED DEFAULT CONSTRUCTOR
        {

        }
        //Parameterized consturctor
        public Employee(int employeeId1, String employeeName1,int employeeAge1)
        {//this is akeyword which is used toaccess the instance variables within the class.
            this.employeeId = employeeId1;
            this.employeeName = employeeName1;
            this.employeeAge = employeeAge1;
           // companyname = "hyd";
           //****without this keyword also it will work.but we will confuse if you use same variables.
            // employeeId = employeeId1;
            //employeeName = employeeName1;
            //employeeAge = employeeAge1;
        }
//**you can't apply accessmodifier to static constructor.it will throw compiletime error
        //public static Employee()
        // {
        //     companyname = "hyd";
        // }

        //***Static constructor can't conatian parameters.if you apply parameters it will throw error.
        // static Employee(int employeeId1, String employeeName1, int employeeAge1)
        //{
        //    companyname = "hyd";
        //}
        static Employee()
        {//Static constructor is used to assig the data for static variables only.
            //you can't assign the data to non static variables inside constructor.if you write non static variales it will throw compiletime error.
            companyname = "JNTU";
            //employeeAge = 10;
        }
        public void DisplayEmployeeData()
        {
            //By using this keyword we can access the instance instance variables only inside the class only.
            Console.WriteLine(this.employeeAge);//non static variables/Instance variables we can access by using this.
            Console.WriteLine(this.employeeName);
            Console.WriteLine(this.employeeId);
            Console.WriteLine(companyname);//you can't access static variables with this.
            Console.WriteLine("employeeData");
        }
    }
}
