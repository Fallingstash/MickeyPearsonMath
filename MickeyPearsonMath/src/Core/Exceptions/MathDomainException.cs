using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MickeyPearsonMath.src.Core.Exceptions {
  public class MathDomainException : Exception {
    public MathDomainException(string message) : base(message) { }
  }
}
