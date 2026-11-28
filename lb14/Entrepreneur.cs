using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class Entrepreneur : ITaxPayer
    {
        public string Name { get; set; }
        public double Income { get; set; }
        public double Expenses { get; set; }

        public Entrepreneur(string name, double income, double expenses)
        {
            Name = name;
            Income = income;
            Expenses = expenses;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitEntrepreneur(this);
        }

        public string SubmitDeclaration()
        {
            return $"{Name} submitted entrepreneur tax declaration. Income: {Income}, Expenses: {Expenses}";
        }
    }
}
