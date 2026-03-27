using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public interface IVisitor
    {
        void VisitIndividual(Individual individual);
        void VisitEntrepreneur(Entrepreneur entrepreneur);
        void VisitCompany(Company company);
    }

}
