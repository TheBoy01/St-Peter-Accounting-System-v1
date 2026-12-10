using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace Uploadingv5.Repository.Connection
{
    public class Encryption
    {
        #region encrypt

        public string EncryptNew(string input)
        {
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(input);
            byte[] hash = md5.ComputeHash(inputBytes);
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i <= hash.Length - 1; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }
            return sb.ToString();
        }

        public String Encrypt(string inputPassword)
        {
            int strTempChar = 0;
            char[] _inputPassword = inputPassword.ToCharArray();
            string _outputPassword = string.Empty;

            for (int i = 0; i < _inputPassword.Length; i++)
            {
                if (Convert.ToInt32(_inputPassword[i]) < 128)
                {
                    strTempChar = Convert.ToInt32(_inputPassword[i]) + 128;
                }
                else if (Convert.ToInt32(_inputPassword[i]) > 128)
                {
                    strTempChar = Convert.ToInt32(_inputPassword[i]) - 128;
                }
                _inputPassword[i] = Convert.ToChar(strTempChar);
                _outputPassword += _inputPassword[i].ToString();
            }
            return _outputPassword;
        }

        public String Decrypt(string inputEncrypted)
        {
            char strTempChar = new char();
            char[] _inputPassword = inputEncrypted.ToCharArray();
            string _outputPassword = string.Empty;

            for (int i = 0; i < _inputPassword.Length; i++)
            {
                if (Convert.ToInt32(_inputPassword[i]) > 128)
                {
                    strTempChar = Convert.ToChar(Convert.ToInt32(_inputPassword[i]) - 128);
                }
                else if (Convert.ToInt32(_inputPassword[i]) < 128)
                {
                    strTempChar = Convert.ToChar(Convert.ToInt32(_inputPassword[i]) + 128);
                }
                _inputPassword[i] = strTempChar;
                _outputPassword += _inputPassword[i].ToString();
            }
            return _outputPassword;
        }
        #endregion
    }
}
