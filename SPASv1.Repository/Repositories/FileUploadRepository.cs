using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using SPASv1.Repository.Utility;
using System.Windows.Forms;
using System.IO;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class FileUploadRepository
    {
        private MSExcelDBManager conn;
         
        public DataTable readExcelFileContents_APV(string SourceFile)
        {
            conn = new MSExcelDBManager(SourceFile);

            StringBuilder stbQuery = new StringBuilder();
            //stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [AccountCode] IS NOT NULL and [AccountDesc] IS NOT NULL and [DepartmentCode] IS NOT NULL and [Debit] IS NOT NULL and [Credit] IS NOT NULL");
            stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [AccountCode] IS NOT NULL and [AccountDesc] IS NOT NULL");

            //IList<qryExcelFileContent> _qryExcelFileContent = new List<qryExcelFileContent>();
            //DataTable dt;

            return  conn.FetchData(stbQuery);

            //return conn.FetchData(stbQuery);

        }



        public DataTable readBatchUpload(string SourceFile)
        {
            conn = new MSExcelDBManager(SourceFile);

            StringBuilder stbQuery = new StringBuilder();
            //stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [Reference No] IS NOT NULL and [Class ID] IS NOT NULL and [Vendor ID] and [Account Department Code] IS NOT NULL and [Amount Due] IS NOT NULL AND [Remarks] IS NOT NULL");
            stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [Reference No] IS NOT NULL");
            //stbQuery.Append("SELECT [Vendor Bank Account No] FROM [Sheet1$]");
            

            //IList<qryExcelFileContent> _qryExcelFileContent = new List<qryExcelFileContent>();
            //DataTable dt;
         
            return conn.FetchData(stbQuery);

            //return conn.FetchData(stbQuery);

        }

        public DataTable readICRExcelFile(string ICR_ExcelFile, string SheetName)
        {
            conn = new MSExcelDBManager(ICR_ExcelFile);
            
            StringBuilder stbQuery = new StringBuilder();
            stbQuery.Append("SELECT * FROM [" + SheetName + "$]");

            return conn.FetchData(stbQuery); 

        }

        public DataTable readExcelFilePRDetails(string SourceFile)
        {
            conn = new MSExcelDBManager(SourceFile);

            StringBuilder stbQuery = new StringBuilder();
            stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [DepartmentCode] IS NOT NULL and [ChargePercentage] IS NOT NULL and [ChargeAmount] IS NOT NULL");

            //IList<qryExcelFileContent> _qryExcelFileContent = new List<qryExcelFileContent>();
            //DataTable dt;

            return conn.FetchData(stbQuery);

            //return conn.FetchData(stbQuery);
        }

        public DataTable readPaymentRequestBatchUploadExcel(string SourceFile)
        {
            conn = new MSExcelDBManager(SourceFile);

            StringBuilder stbQuery = new StringBuilder();
            stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [ClassID] IS NOT NULL and [AmountDue] IS NOT NULL and [DueDate] IS NOT NULL and [Reference] IS NOT NULL");

            //IList<qryExcelFileContent> _qryExcelFileContent = new List<qryExcelFileContent>();
            //DataTable dt;

            return conn.FetchData(stbQuery);
        }

        public DataTable readBatchUpload_CheckIfRF(string SourceFile)
        {
            conn = new MSExcelDBManager(SourceFile);

            StringBuilder stbQuery = new StringBuilder();
            stbQuery.Append("SELECT [Class ID] FROM [Sheet1$] WHERE [Vendor ID] IS NOT NULL");

            //IList<qryExcelFileContent> _qryExcelFileContent = new List<qryExcelFileContent>();
            //DataTable dt;

            return conn.FetchData(stbQuery);
        }

        public DataTable readExcelFileDetails(string SourceFile)
        {
            conn = new MSExcelDBManager(SourceFile);

            StringBuilder stbQuery = new StringBuilder();
            //stbQuery.Append("SELECT * FROM [Sheet1$] WHERE [AccountCode] IS NOT NULL and [AccountDesc] IS NOT NULL and [DepartmentCode] IS NOT NULL and [Debit] IS NOT NULL and [Credit] IS NOT NULL");
            stbQuery.Append("SELECT * FROM [Sheet1$]");

            //IList<qryExcelFileContent> _qryExcelFileContent = new List<qryExcelFileContent>();
            //DataTable dt;

            return conn.FetchData(stbQuery);

            //return conn.FetchData(stbQuery);

        }

    }
}
