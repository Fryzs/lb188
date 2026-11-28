using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class TaxCalculatorVisitor : IVisitor
    {
        /// <summary>Результати обходу (раніше кожен показувався окремим вікном).</summary>
        public List<string> Results { get; } = new List<string>();

        public void VisitIndividual(Individual individual)
        {
            double tax = individual.Income * 0.1; // 10% податок
            Results.Add($"{individual.Name}'s tax: {tax:0.00}");
        }

        public void VisitEntrepreneur(Entrepreneur entrepreneur)
        {
            double taxable = entrepreneur.Income - entrepreneur.Expenses;
            double tax = taxable > 0 ? taxable * 0.15 : 0; // 15% податок
            Results.Add($"{entrepreneur.Name}'s tax: {tax:0.00}");
        }

        public void VisitCompany(Company company)
        {
            double tax = company.Revenue * 0.2; // 20% податок
            Results.Add($"{company.CompanyName}'s tax: {tax:0.00}");
        }
    }
}
