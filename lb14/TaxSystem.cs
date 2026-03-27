using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public class TaxSystem
    {
        public List<ITaxPayer> TaxPayers { get; } = new List<ITaxPayer>();

        public void AddTaxPayer(ITaxPayer payer)
        {
            TaxPayers.Add(payer);
        }

        public void ProcessVisitor(IVisitor visitor)
        {
            foreach (var payer in TaxPayers)
            {
                payer.Accept(visitor);
            }
        }
    }
}
