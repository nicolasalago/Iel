using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace IEL.Web.Models.Validation
{
    public class CpfAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is null) return true;
            var cpf = Regex.Replace(value.ToString()!, "[^0-9]", "");
            if (cpf.Length != 11) return false;
            if (new string(cpf[0], 11) == cpf) return false;

            bool Check(int len)
            {
                int sum = 0, weight = len + 1;
                for (int i = 0; i < len; i++) sum += (cpf[i] - '0') * (weight--);
                int mod = sum % 11;
                int dv = mod < 2 ? 0 : 11 - mod;
                return (cpf[len] - '0') == dv;
            }

            return Check(9) && Check(10);
        }

        public override string FormatErrorMessage(string name) => $"{name} inválido.";
    }
}
    