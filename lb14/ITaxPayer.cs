using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb14
{
    public interface ITaxPayer
    {
        void Accept(IVisitor visitor);
        string SubmitDeclaration();
    }
}
