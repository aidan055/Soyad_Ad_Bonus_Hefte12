
using System;

namespace Aydan_Bonus_Hefte12
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message)
            : base(message)
        {
        }
    }
}
