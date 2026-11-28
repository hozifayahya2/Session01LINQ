using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_01_LINQ
{
    public class Helper : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }
}
