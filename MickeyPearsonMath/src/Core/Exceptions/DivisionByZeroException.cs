using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MickeyPearsonMath.src.Core.Exceptions {
  public class DivisionByZeroException : MathDomainException {
    public DivisionByZeroException()
        : base("Деление на ноль недопустимо в этой вселенной") { }
  }
}
