using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity.Validation;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Data;
using System.ComponentModel;
using System.Xml;
using System.Configuration;
using SPASv1.Domain.Views;
using Newtonsoft.Json;
using System.Runtime.InteropServices;
using System.Linq;

namespace SPASv1.Service.Utilities
{
    public static class Utility
    {
        private static string _ExceptionMessage;
        public static decimal CountDecimalPlaces(decimal dec)
        {
            Console.Write("{0}: ", dec);
            int[] bits = Decimal.GetBits(dec);
            ulong lowInt = (uint)bits[0];
            ulong midInt = (uint)bits[1];
            int exponent = (bits[3] & 0x00FF0000) >> 16;
            int result = exponent;
            ulong lowDecimal = lowInt | (midInt << 32);
            while (result > 0 && (lowDecimal % 10) == 0)
            {
                result--;
                lowDecimal /= 10;
            }

            return result;
        }

        public static bool IsValidEntity(object entitymodel)
        {

            StringBuilder sb = new StringBuilder();
            bool isvalidentity = true;

            ValidationContext validationcontext = new ValidationContext(entitymodel, null, null);
            IList<ValidationResult> errors = new List<ValidationResult>();

            if (!Validator.TryValidateObject(entitymodel, validationcontext, errors, true))
            {
                isvalidentity = false;
                foreach (ValidationResult result in errors)
                {
                    sb.AppendLine(result.ErrorMessage);
                }
            }

            if (isvalidentity == false)
            {
                throw new Exception(sb.ToString());
            }
            else
            {
                return isvalidentity;
            }
        }

        public static string Replace_SpecialChar(string _Sentence)
        {
            //if (string.IsNullOrEmpty(_Sentence))
            //{
            //    return string.Empty;
            //}

            string _ReturnString = string.Empty;

            foreach (char item in _Sentence)
            {
                switch (item)
                {
                    case 'ñ':
                        _ReturnString += 'n';
                        break;
                    case 'Ñ':
                        _ReturnString += 'N';
                        break;
                    case '&':
                        _ReturnString += "And";
                        break;
                    case '\n':
                        _ReturnString += " ";
                        break;
                    case '\'':
                        _ReturnString += " ";
                        break;
                    default:
                        _ReturnString += item;
                        break;
                }
            }

            return _ReturnString;
        }

        public static DataTable ToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection props =
            TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();

            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];

                //table.Columns.Add(prop.Name, prop.PropertyType);

                DataColumn column;

                column = new DataColumn();

                column.ColumnName = prop.Name;

                //column.AllowDBNull = true;

                column.DataType = prop.PropertyType;

                column.Caption = prop.DisplayName;

                table.Columns.Add(column);

                //table.Columns.Add(prop.Name, prop.PropertyType); 
            }
            object[] values = new object[props.Count];
            if (data != null)
            {
                foreach (T item in data)
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        values[i] = props[i].GetValue(item);
                    }
                    table.Rows.Add(values);
                }
            }

            return table;
        }

        public static bool IsNumeric(this string text) { double _out; return double.TryParse(text, out _out); }

        public static string ToOrdinal(int number)
        {
            if (number <= 0) return number.ToString();
            switch (number % 100)
            {
                case 11:
                case 12:
                case 13:
                    return number + "th";
            }

            switch (number % 10)
            {
                case 1:
                    return number + "st";
                case 2:
                    return number + "nd";
                case 3:
                    return number + "rd";
                default:
                    return number + "th";
            }
        }

        public static string MaskString(string MobileNo)
        {
            string _Mask = "*****";
            string _ReturnString = MobileNo.Substring(0, 4) + _Mask + MobileNo.Substring(MobileNo.Length - 2, 2);

            return _ReturnString;
        }

        public static string ReplaceOrdinal(string _OrigString)
        {

            string _ReturnString = _OrigString.ToUpper();

            return _ReturnString.Replace("ST", "").Replace("ND", "").Replace("RD", "").Replace("TH", "");

        }

        public static string GetScheduleInReferenceNo(string _ReferenceNo)
        {
            string _ROPSchedule = string.Empty;
            _ROPSchedule = _ReferenceNo.Substring(_ReferenceNo.LastIndexOf("ROP") + 3);

            return _ROPSchedule;
        }

        public static void updateConfigFile(string _companyCode)
        {
            StringBuilder Con = new StringBuilder();
            Con.Append("Server=" + ConfigurationManager.AppSettings.Get("Server") + ";");
            Con.Append("Database=" + _companyCode + ";");
            Con.Append("User Id=" + ConfigurationManager.AppSettings.Get("Id") + ";");
            Con.Append("Password=" + ConfigurationManager.AppSettings.Get("Password") + ";");
            Con.Append("Connection Timeout=" + ConfigurationManager.AppSettings.Get("Timeout"));


            XmlDocument XmlDoc = new XmlDocument();
            XmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            foreach (XmlElement xElement in XmlDoc.DocumentElement)
            {
                if (xElement.Name == "connectionStrings")
                {
                    foreach (XmlNode node in xElement.ChildNodes)
                    {
                        if (node.Attributes[0].Value.Equals("DBContext"))
                        {
                            //xElement.FirstChild.Attributes[1].Value = Con.ToString();
                            node.Attributes[1].Value = Con.ToString();
                            break;
                        }
                    }
                }
            }
            XmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            ConfigurationManager.RefreshSection("connectionStrings");
        }


        public static void UpdateSPASv2PRStatus(qryUpdateStatusAuth _qryUpdatePR, string _SystemCode)
        {
            if (string.IsNullOrEmpty(_SystemCode) || string.IsNullOrWhiteSpace(_SystemCode) || _SystemCode.ToUpper() != "SPASV2")
            {
                return;
            }

            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;

                qryUpdateStatusAuth _SPASv2PR = _qryUpdatePR;

                ////down JsonConvert dll via Nuget NewtonSoft.Json

                var stringPayload = JsonConvert.SerializeObject(_SPASv2PR);
                HttpWebRequest vBranchAPIRequest = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings.Get("SPASv2_API")); //Dapat naka App.config ang URL

                vBranchAPIRequest.Method = "POST";
                vBranchAPIRequest.ContentType = "application/json";

                ////bool _EstoreNotifSuccess = false;


                vBranchAPIRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("sa:$PGG3T1CeP@202150_70")); //Pati ito nasa App.Config
                vBranchAPIRequest.ContentLength = stringPayload.ToString().Length;
                vBranchAPIRequest.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                using (var streamWriter = new StreamWriter(vBranchAPIRequest.GetRequestStream()))
                {
                    streamWriter.Write(stringPayload);
                    streamWriter.Close();

                    using (HttpWebResponse response = (HttpWebResponse)vBranchAPIRequest.GetResponse())
                    {
                        ////Your Code here
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public static string GetSheetName(string ICR_ExcelFile)
        {
            string SheetName = string.Empty;
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel.Workbook excelBook = xlApp.Workbooks.Open(ICR_ExcelFile);

            //String[] excelSheets = new String[excelBook.Worksheets.Count];
            //int i = 0;
            foreach (Microsoft.Office.Interop.Excel.Worksheet wSheet in excelBook.Worksheets)
            {
                SheetName = wSheet.Name;
                break;
            }

            excelBook.Close();
            xlApp.Quit();
            Marshal.FinalReleaseComObject(xlApp);
            Marshal.FinalReleaseComObject(excelBook);
            GC.Collect();

            return SheetName;
        }

        public static void ConcatExceptionMessage(List<String> Compilation, String Message)
        {
            _ExceptionMessage = String.Empty;
            _ExceptionMessage = Message;

            if (Compilation.Count > 0)
            {
                foreach (String _row in Compilation)
                {
                    _ExceptionMessage = _ExceptionMessage + "\n" + _row;
                }

                throw new Exception(_ExceptionMessage);
            }
        }

        public static bool CheckSpecialChar(string input, int PaymentType)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            string specialChar = string.Empty;
            switch (PaymentType)
            {
                case 3:
                    specialChar = @"|!$%=?»«@£§€{};~`<>Ü";
                    break;
                default:
                    specialChar = @"|!$%=?»«@£§€{};~`<>Ü*#Ññ";
                    break;
            }

            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

        public static bool HasInvalidChar(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            string specialChar = string.Empty;
            //switch (PaymentType)
            //{
            //    case 3:
            //        specialChar = @"|!$%=?»«@£§€{};~`<>Ü";
            //        break;
            //    default:
            specialChar = @"|'!$%=?»«@£§€{};~`<>Ü*#Ññ";
            //        break;
            //}

            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

    }
}
