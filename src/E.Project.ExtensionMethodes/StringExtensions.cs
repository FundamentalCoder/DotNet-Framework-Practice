using System;
using System.Collections.Generic;
using System.Text;

namespace E.Project.ExtensionMethodes
{
    static class StringExtensions
    {
        public static bool IsNotEmpty(this string s)
        {
            return !s.IsEmpty();
        }

        public static bool IsEmpty(this string s)
        {
            return string.IsNullOrEmpty(s);
        }
    }
}
