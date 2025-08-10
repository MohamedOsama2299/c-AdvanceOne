using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace c_AdvanceOne
{
    internal class Employee :IEquatable<Employee>
    {
        public int ID { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public double Salary { get; set; }
    //Operator Overloading ==
    public static bool operator ==(Employee left, Employee right)
    {
        return left.ID == right.ID && left.Name == right.Name && left.Age == right.Age && left.Salary == right.Salary;
    }
    public static bool operator !=(Employee left, Employee right)
    {
        return left.ID != right.ID || left.Name != right.Name || left.Age != right.Age || left.Salary != right.Salary;
    }
    public override string ToString()
    {
        return $"ID{ID}, Name:{Name}, Salary:{Salary}, Age {Age}";
    }

    public bool Equals(Employee other)
    {
        if (other is null)
            return false;
        else
            return this == other;
    }
}
