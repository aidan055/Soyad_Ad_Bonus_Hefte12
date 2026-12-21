
using System;

namespace Aydan_Bonus_Hefte12
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string message)
            : base(message)
        {
        }
    }
}
