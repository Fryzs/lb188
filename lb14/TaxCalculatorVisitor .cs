using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class TaxCalculatorVisitor : IVisitor
    {
        public void VisitIndividual(Individual individual)
        {
            double tax = individual.Income * 0.1; // 10% податок
            MessageBox.Show($"{individual.Name}'s tax: {tax}");
        }

        public void VisitEntrepreneur(Entrepreneur entrepreneur)
        {
            double taxable = entrepreneur.Income - entrepreneur.Expenses;
            double tax = taxable > 0 ? taxable * 0.15 : 0; // 15% податок
            MessageBox.Show($"{entrepreneur.Name}'s tax: {tax}");
        }

        public void VisitCompany(Company company)
        {
            double tax = company.Revenue * 0.2; // 20% податок
            MessageBox.Show($"{company.CompanyName}'s tax: {tax}");
        }
    }
}
