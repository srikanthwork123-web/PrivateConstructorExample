using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrivateConstructorExample
{
    internal class Program
    {
        static void Main(string[] args)
        {//If you create private constructor in a class,if you create object at outside class it will throw compiletime error.(beacuse private related methods,variables constructor we can't access outside.due to that it will throw error .
            Employee obj2 = new Employee();//(ERROR:INACCESSIBLE DUE TO  IT'S PROTECTION LEVEL)
             // Console.WriteLine(obj2.employeeAge);
            Employee empObj = new Employee(10,"sachin",20);
            Console.WriteLine(empObj.employeeName);//accessing the classvariables outside by using objectname.variablename;
            Console.WriteLine(empObj.employeeId);
            Console.WriteLine(empObj.employeeAge);
            empObj.DisplayEmployeeData();
        }
    }
}
