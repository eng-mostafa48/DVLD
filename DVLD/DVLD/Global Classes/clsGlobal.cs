using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Buisness;
using Microsoft.Win32;


namespace DVLD.Classes
{
    using Microsoft.Win32;
    using System;

    internal static class clsGlobal
    {
        public static clsUser CurrentUser;

        private const string RegistrySubKey = @"SOFTWARE\DVLD";
        private const string UsernameValue = "UserName";
        private const string PasswordValue = "PassWord";

        public static bool RememberUsernameAndPassword(string username, string password)
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    using (RegistryKey key = baseKey.CreateSubKey(RegistrySubKey, writable: true))
                    {
                        if (string.IsNullOrEmpty(username))
                        {

                            key.DeleteValue(UsernameValue, throwOnMissingValue: false);
                            key.DeleteValue(PasswordValue, throwOnMissingValue: false);
                        }
                        else
                        {
                            
                            key.SetValue(UsernameValue, username, RegistryValueKind.String);
                            key.SetValue(PasswordValue, password, RegistryValueKind.String);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving credentials: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredential(ref string username, ref string password)
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    using (RegistryKey key = baseKey.OpenSubKey(RegistrySubKey, writable: false))
                    {
                        if (key == null)
                            return false;

                        username = key.GetValue(UsernameValue) as string;
                        password = key.GetValue(PasswordValue) as string;

                        return !(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving credentials: {ex.Message}");
                return false;
            }
        }
    }
}

