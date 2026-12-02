using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Exceptions
{
    public class DuplicatePersonContactException :Exception
    {
        public DuplicatePersonContactException(string message) : base(message) 
        { 

        }
    }
}
