using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Win32;
using System.Globalization;

namespace Proeis_RJ___RPA_Std.Validator
{
    internal static class LicUso
    {
        private const string pthKey = "SOFTWARE\\SystemEnv\\Config\\Ex\\Lic\\Count";

        private static void GravarDia()
        {
            using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(pthKey, true))
            {
                registryKey.SetValue("Day", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
            }
        }

        private static string ObterDia()
        {
            try
            {
                using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(pthKey))
                {
                    return (string)registryKey.GetValue("Day", "");
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        internal static bool ValidaChave(string chave)
        {
            string dtLimite = "10-11-2021";

            if (chave == "CASC1258XIZAC963AF" && DateTime.ParseExact(dtLimite, "dd-MM-yyyy", CultureInfo.CreateSpecificCulture("pt-BR")) >= DateTime.Now)
            {
                string diasReg = ObterDia();

                if (!string.IsNullOrEmpty(diasReg) && DateTime.ParseExact(diasReg, "yyyyMMddHHmmssfff",
                    CultureInfo.CreateSpecificCulture("pt-BR")) > DateTime.ParseExact(dtLimite, "dd-MM-yyyy", CultureInfo.CreateSpecificCulture("pt-BR")))
                {
                    return false;
                }

                GravarDia();

                return true;
            }

            return false;
        }
    }
}
