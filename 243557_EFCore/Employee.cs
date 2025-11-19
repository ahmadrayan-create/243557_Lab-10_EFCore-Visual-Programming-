using System;
namespace _243557_EFCore
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string CNIC { get; set; }
        public string Designation { get; set; }
        public decimal Salary { get; set; }
        public string Department { get; set; }
        public DateTime ? HireDate { get; set; }
    }
}