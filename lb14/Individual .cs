using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class Individual : ITaxPayer
    {
        public string Name { get; set; }
        public double Income { get; set; }

        public Individual(string name, double income)
        {
            Name = name;
            Income = income;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitIndividual(this);
        }

        public string SubmitDeclaration()
        {
            return $"{Name} submitted individual tax declaration. Income: {Income}";
        }
    }
}
