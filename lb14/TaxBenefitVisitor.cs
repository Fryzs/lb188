using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class TaxBenefitVisitor : IVisitor
    {
        /// <summary>Результати обходу (раніше кожен показувався окремим вікном).</summary>
        public List<string> Results { get; } = new List<string>();

        public void VisitIndividual(Individual individual)
        {
            string benefit = individual.Income < 5000 ? "Eligible for small income benefit" : "No benefits";
            Results.Add($"{individual.Name}: {benefit}");
        }

        public void VisitEntrepreneur(Entrepreneur entrepreneur)
        {
            string benefit = entrepreneur.Expenses > 1000 ? "Eligible for expense deduction" : "No benefits";
            Results.Add($"{entrepreneur.Name}: {benefit}");
        }

        public void VisitCompany(Company company)
        {
            string benefit = company.Employees > 50 ? "Eligible for employment incentive" : "No benefits";
            Results.Add($"{company.CompanyName}: {benefit}");
        }
    }
}
