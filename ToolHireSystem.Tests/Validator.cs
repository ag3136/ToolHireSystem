using System;
using System.Text.RegularExpressions;

namespace ToolHireSystem
{
    public class Validator
    {
        public static Boolean ValType(string type)
        {
            Regex typeChk = new("^[a-zA-Z ]*$");
            return typeChk.IsMatch(type);
        }

        public static Boolean ValDesc(string desc)
        {
            Regex descChk = new("^[a-zA-Z. ]*$");
            return descChk.IsMatch(desc);
        }

        public static Boolean ValPrice(decimal price)
        {
            return price > 0;
        }

        public static Boolean Valname(string name)
        {
            Regex typeChk = new("^[a-zA-Z ]*$");
            return typeChk.IsMatch(name) && name != "";
        }

        public static Boolean ValLastName(string name)
        {
            Regex typeChk = new("^[a-zA-Z ]*$");
            return typeChk.IsMatch(name) && name != "";
        }
    }
}
