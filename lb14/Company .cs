using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class Company : ITaxPayer
    {
        public string CompanyName { get; set; }
        public double Revenue { get; set; }
        public int Employees { get; set; }

        public Company(string companyName, double revenue, int employees)
        {
            CompanyName = companyName;
            Revenue = revenue;
            Employees = employees;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitCompany(this);
        }

        public string SubmitDeclaration()
        {
            return $"{CompanyName} submitted company tax declaration. Revenue: {Revenue}, Employees: {Employees}";
        }
    }
}
