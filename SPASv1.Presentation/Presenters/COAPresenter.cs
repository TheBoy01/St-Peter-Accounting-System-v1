using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Domain.LookUps;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Models;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.IO;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Presenters
{
   public class COAPresenter: Notification
    {
       ICOAView _ICOAView;
       private ServiceUnit _ServiceUnit;
       private RefGLOption_COA _RefGLOption_COA;
       private TblChartOfAccounts _TblChartOfAccounts;
       private TblChartOfAccountsTerritory _TblChartOfAccountsTerritory;
       private TblChartOfAccountsDivision _TblChartOfAccountsDivision;
       private TblChartOfAccountsDepartment _TblChartOfAccountsDepartment;
       private IList<RefType> _ListRefType;
       private IList<RefCategory> _ListRefCategory;
       private IList<RefNormalBalance> _ListRefNormalBalance;
       private IList<RefGLOption> _ListRefGroupAccount;
       private Excel.Application xlApp;
       private Excel.Workbook xlWorkBook;
       private Excel.Worksheet xlWorkSheet;

       public COAPresenter(ICOAView ICOAView)
       {
           this._ICOAView = ICOAView;
           _ServiceUnit = new ServiceUnit();
           Change += _ICOAView.GetMessage;
       }

       public void PopulateCmbCOAClassCode()
       {
           try
           {
               this._ICOAView.RefType = _ServiceUnit.COAService.GetRefClassCode();
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
       }

       public void PopulateCmbCOACategory()
       {
           try
           {
               this._ICOAView.RefCategory = _ServiceUnit.COAService.GetRefCategory();
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
       }

       public void PopulateCmbCOANormalBalance()
       {
           try
           {
               this._ICOAView.RefNormalBalance = _ServiceUnit.COAService.GetRefNormalBalance();
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
       }

       public void PopulateCmbGrpAccountType()
       {
           try
           {
               _ICOAView.ListRefGroupAccountType = new List<RefGroupAccountType>();
               _ICOAView.ListRefGroupAccountType = _ServiceUnit.COAService.getGroupAccountType();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void UpdateCOALoader()
       {
           try
           {
               var missing = System.Reflection.Missing.Value;

               xlApp = new Excel.Application();
               xlWorkBook = xlApp.Workbooks.Open(_ICOAView.ExcelFile, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
               //xlWorkBook = xlApp.Workbooks.Open(@"C:\Users\Rob\Desktop\COA LOADER.xls", false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);

               xlWorkSheet = (Excel.Worksheet)xlApp.ActiveWorkbook.Sheets["DataSource"];
               xlWorkSheet.UsedRange.ClearContents();

               xlWorkSheet.Cells[1, 1] = "Account Type";

               _ListRefType = new List<RefType>();
               _ListRefType = _ServiceUnit.COAService.GetRefClassCode();

               for (int _currentRow = 0; _currentRow < _ListRefType.Count; _currentRow++)
               {
                   xlWorkSheet.Cells[1 + (_currentRow + 1), 1] = _ListRefType[_currentRow].Type.ToString();
               }

               xlWorkSheet.Cells[1, 3] = "Category";

               _ListRefCategory = new List<RefCategory>();
               _ListRefCategory = _ServiceUnit.COAService.GetRefCategory();

               for (int _currentRow = 0; _currentRow < _ListRefCategory.Count; _currentRow++)
               {
                   xlWorkSheet.Cells[1 + (_currentRow + 1), 3] = _ListRefCategory[_currentRow].Category.ToString();
               }

               xlWorkSheet.Cells[1, 5] = "Typical Balance";

               _ListRefNormalBalance = new List<RefNormalBalance>();
               _ListRefNormalBalance = _ServiceUnit.COAService.GetRefNormalBalance();

               for (int _currentRow = 0; _currentRow < _ListRefNormalBalance.Count; _currentRow++)
               {
                   xlWorkSheet.Cells[1 + (_currentRow + 1), 5] = _ListRefNormalBalance[_currentRow].NormalBalance.ToString();
               }

               xlWorkSheet.Cells[1, 7] = "Group Account";

               _ListRefGroupAccount = new List<RefGLOption>();
               _ListRefGroupAccount = _ServiceUnit.COAService.getGroupAccount();

               for (int _currentRow = 0; _currentRow < _ListRefGroupAccount.Count; _currentRow++)
               {
                   xlWorkSheet.Cells[1 + (_currentRow + 1), 7] = _ListRefGroupAccount[_currentRow].Description.ToString();
               }

               xlWorkBook.Application.DisplayAlerts = false;
               xlWorkBook.CheckCompatibility = false;
               xlWorkBook.Save();

               System.Diagnostics.Process.Start(Path.GetDirectoryName(_ICOAView.ExcelFile));
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message.ToString(), false);
           }
           finally
           {
               xlWorkBook.Close(false);
               xlApp.Quit();

               Marshal.ReleaseComObject(xlWorkSheet);
               Marshal.ReleaseComObject(xlWorkBook);
               Marshal.ReleaseComObject(xlApp);
           }
       }

       public void GetAllCOA()
       {
           try
           {
               _ICOAView.ListTblChartOfAccounts = _ServiceUnit.COAService.getChartOfAccounts();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void GetExcelCOA()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Opening file " + _ICOAView.LoadingValue.ToString() + " %";

               _ICOAView.DtChartOfAccounts = _ServiceUnit.COAService.getExcelCOADetails(_ICOAView.ExcelFile);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Opening file " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void LoadSelectedCOA()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               _ICOAView.TblChartOfAccounts = _ServiceUnit.COAService.getTblChartOfAccount(_ICOAView.TblChartOfAccounts.AccountCode);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveNewCOA()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.NewChartOfAccount(_ICOAView.TblChartOfAccounts);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New chart of account has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveListNewCOA()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               foreach (DataRow _row in _ICOAView.DtChartOfAccounts.Rows)
               {
                   _TblChartOfAccounts = new TblChartOfAccounts
                   {
                       AccountCode = _row["Account Code"].ToString(),
                       AccountDesc = _row["Account Description"].ToString(),
                       Type = _row["Account Type"].ToString(),
                       Category = _row["Category"].ToString(),
                       NormalBalance = _row["Typical Balance"].ToString(),
                       AuditUser = _ICOAView.TblUser.EmpCode,
                       EditUser = _ICOAView.TblUser.EmpCode
                   };

                   //_RefGLOption_COA = new RefGLOption_COA
                   //{
                   //    TemplateCode = _ServiceUnit.COAService.getGroupAccount().Where(a => a.Description == _row["Group Account"].ToString()).Select(a => a.TemplateCode).FirstOrDefault(),
                   //    AccountCode = _TblChartOfAccounts.AccountCode,
                   //    AccountDesc = _TblChartOfAccounts.AccountDesc
                   //};
                   
                   _ServiceUnit.COAService.NewChartOfAccount(_TblChartOfAccounts);

                   _ICOAView.LoadingValue = ((_ICOAView.DtChartOfAccounts.Rows.IndexOf(_row) + 1) * 100) / _ICOAView.DtChartOfAccounts.Rows.Count;
                   _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";
               }

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New chart of account has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void UpdateCOA()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.UpdateTblChartOfAccount(_ICOAView.TblChartOfAccounts);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New chart of account has been successfully updated!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void DeleteCOA()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.DeleteTblChartOfAccount(_ICOAView.TblChartOfAccounts);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully delete!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void LoadViewCOAGroup()
       {
           try
           {
               _ICOAView.ListCOAGrouping = new List<vw_GroupAccount>();
               _ICOAView.ListCOAGrouping = _ServiceUnit.COAService.getListViewGroupAccount();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void GetAllGroupAccount()
       {
           try
           {
               _ICOAView.ListGroupAccount = _ServiceUnit.COAService.getListGroupAccount();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void LoadSelectedGroup()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               _ICOAView.RefGroupAccount = _ServiceUnit.COAService.LoadGroupAccount(_ICOAView.RefGroupAccount);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveNewGroup()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new group of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.InsertGroupAccount(_ICOAView.RefGroupAccount);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new group of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New group of account has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void UpdateGroup()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Updating group account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.UpdateGroupAccount(_ICOAView.RefGroupAccount);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Updating group account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Group account has been updated!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void DeleteGroup()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Deleting group of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.DeleteGroupAccount(_ICOAView.RefGroupAccount);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Deleting group of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(_ICOAView.RefGroupAccount.GrpDesc + " has been removed!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void GetAllTerritory()
       {
           try
           {
               _ICOAView.ListTblChartOfAccountsTerritory = _ServiceUnit.COAService.getCOATerritory();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void GetAllDivision()
       {
           try
           {
               _ICOAView.ListqryDivisionCOALookUp = _ServiceUnit.COAService.getCOADivision();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void GetAllDepartment()
       {
           try
           {
               _ICOAView.ListqryDepartmentCOALookUp = _ServiceUnit.COAService.getCOADepartment();
           }
           catch (Exception ex)
           {
               this.NotifyInterface(ex.Message, false);
           }
       }

       public void LoadSelectedTerritory()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               _ICOAView.TblChartOfAccountsTerritory = _ServiceUnit.COAService.getTerritory(_ICOAView.TblChartOfAccountsTerritory);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void LoadSelectedDivision()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               _ICOAView.TblChartOfAccountsDivision = _ServiceUnit.COAService.getDivision(_ICOAView.TblChartOfAccountsDivision);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void LoadSelectedDepartment()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               _ICOAView.TblChartOfAccountsDepartment = _ServiceUnit.COAService.getDepartment(_ICOAView.TblChartOfAccountsDepartment);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Loading " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveNewTerritory()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new territory " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.NewTerritoryAccount(_ICOAView.TblChartOfAccountsTerritory);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new territory " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New territory has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveNewDivision()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new division " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.NewDivisionAccount(_ICOAView.TblChartOfAccountsDivision);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new division " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New division has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveNewDepartment()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving new department " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.NewDepartmentAccount(_ICOAView.TblChartOfAccountsDepartment);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving new department " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("New department has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void DeleteTerritory()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.DeleteTerritory(_ICOAView.TblChartOfAccountsTerritory);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully delete!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void DeleteDivision()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.DeleteDivision(_ICOAView.TblChartOfAccountsDivision);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully delete!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void DeleteDepartment()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.DeleteDepartment(_ICOAView.TblChartOfAccountsDepartment);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Deleting chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully delete!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void UpdateTerritory()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Updating chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.UpdateTerritory(_ICOAView.TblChartOfAccountsTerritory);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Updating chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully updated!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void UpdateDivision()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Updating chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.UpdateDivision(_ICOAView.TblChartOfAccountsDivision);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Updating chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully updated!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void UpdateDepartment()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Updating chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               _ServiceUnit.COAService.UpdateDepartment(_ICOAView.TblChartOfAccountsDepartment);

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Updating chart of account " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Chart of account was successfully updated!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void GetExcelCodes(String CodeType)
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Opening file " + _ICOAView.LoadingValue.ToString() + " %";

               switch(CodeType.ToUpper())
               {
                   case "TERRITORY": _ICOAView.DtCodes = _ServiceUnit.COAService.GetTerritoryFromExcel(_ICOAView.ExcelFile); break;

                   case "DIVISION": _ICOAView.DtCodes = _ServiceUnit.COAService.GetDivisionFromExcel(_ICOAView.ExcelFile); break;

                   case "DEPARTMENT": _ICOAView.DtCodes = _ServiceUnit.COAService.GetDepartmentFromExcel(_ICOAView.ExcelFile); break;
               }

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Opening file " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface(String.Empty, true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveListTerritory()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving territory " + _ICOAView.LoadingValue.ToString() + " %";

               foreach (DataRow _row in _ICOAView.DtCodes.Rows)
               {
                   _TblChartOfAccountsTerritory = new TblChartOfAccountsTerritory
                   {
                       AccountCode = _row["Account Code"].ToString(),
                       TerritoryCode = _row["Territory Code"].ToString(),
                       TerritoryDesc = _row["Description"].ToString(),
                       TerritoryHead = _row["Officer"].ToString(),
                       AuditUser = _ICOAView.TblUser.EmpCode,
                       EditUser = _ICOAView.TblUser.EmpCode
                   };

                   _ServiceUnit.COAService.NewTerritoryAccount(_TblChartOfAccountsTerritory);

                   _ICOAView.LoadingValue = ((_ICOAView.DtCodes.Rows.IndexOf(_row) + 1) * 100) / _ICOAView.DtCodes.Rows.Count;
                   _ICOAView.LoadingMessage = "Saving territory " + _ICOAView.LoadingValue.ToString() + " %";
               }

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving territory " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Territory has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveListDivision()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving division " + _ICOAView.LoadingValue.ToString() + " %";

               foreach (DataRow _row in _ICOAView.DtCodes.Rows)
               {
                   _TblChartOfAccountsDivision = new TblChartOfAccountsDivision
                   {
                       AccountCode = _row["Account Code"].ToString(),
                       TerritoryCode = _row["Territory Code"].ToString(),
                       DivisionCode = _row["Division Code"].ToString(),
                       DivisionDesc = _row["Description"].ToString(),
                       DivisionHead = _row["Officer"].ToString(),
                       AuditUser = _ICOAView.TblUser.EmpCode,
                       EditUser = _ICOAView.TblUser.EmpCode
                   };

                   _ServiceUnit.COAService.NewDivisionAccount(_TblChartOfAccountsDivision);

                   _ICOAView.LoadingValue = ((_ICOAView.DtCodes.Rows.IndexOf(_row) + 1) * 100) / _ICOAView.DtCodes.Rows.Count;
                   _ICOAView.LoadingMessage = "Saving division " + _ICOAView.LoadingValue.ToString() + " %";
               }

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving division " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Division has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       public void SaveListDepartment()
       {
           try
           {
               _ICOAView.LoadingValue = 0;
               _ICOAView.LoadingMessage = "Saving department " + _ICOAView.LoadingValue.ToString() + " %";

               foreach (DataRow _row in _ICOAView.DtCodes.Rows)
               {
                   _TblChartOfAccountsDepartment = new TblChartOfAccountsDepartment
                   {
                       AccountCode = _row["Account Code"].ToString(),
                       DivisionCode = _row["Division Code"].ToString(),
                       DeptCode = _row["Department Code"].ToString(),
                       DeptDesc = _row["Description"].ToString(),
                       DeptHead = _row["Officer"].ToString(),
                       AuditUser = _ICOAView.TblUser.EmpCode,
                       EditUser = _ICOAView.TblUser.EmpCode
                   };

                   _ServiceUnit.COAService.NewDepartmentAccount(_TblChartOfAccountsDepartment);

                   _ICOAView.LoadingValue = ((_ICOAView.DtCodes.Rows.IndexOf(_row) + 1) * 100) / _ICOAView.DtCodes.Rows.Count;
                   _ICOAView.LoadingMessage = "Saving department " + _ICOAView.LoadingValue.ToString() + " %";
               }

               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "Saving department " + _ICOAView.LoadingValue.ToString() + " %";

               this.NotifyInterface("Department has been saved!", true);
           }
           catch (Exception ex)
           {
               _ICOAView.LoadingValue = 100;
               _ICOAView.LoadingMessage = "ERROR";

               this.NotifyInterface(ex.Message, false);
           }
       }

       #region Rules

       public void CanDoTask(String Rule)
       {
           try
           {
               switch (Rule.ToUpper())
               {
                   case "ALLOW NEW": _ICOAView.CanDoTask = _ServiceUnit.COAService.isAllowedToCreateCOA(_ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "EXCEL COA": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUploadExcelCOA(_ICOAView.ExcelFile); break;

                   case "NEW COA": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateCOA(_ICOAView.TblChartOfAccounts, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "ALLOW EDIT COA": _ICOAView.CanDoTask = _ServiceUnit.COAService.isAllowedToUpdateCOA(_ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "EDIT COA": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUpdateCOA(_ICOAView.TblChartOfAccounts, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "DELETE COA": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanDeleteCOA(_ICOAView.TblChartOfAccounts, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "LIST COA": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateCOAList(_ICOAView.DtChartOfAccounts, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "SAVE GRP": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateGroup(_ICOAView.RefGroupAccount); break;

                   case "EDIT GRP": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanEditGroup(_ICOAView.RefGroupAccount, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "DELETE GRP": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanDeleteGroup(_ICOAView.RefGroupAccount, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "NEW TERRITORY": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateTerritory(_ICOAView.TblChartOfAccountsTerritory, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "NEW DIVISION": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateDivision(_ICOAView.TblChartOfAccountsDivision, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "NEW DEPARTMENT": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateDepartment(_ICOAView.TblChartOfAccountsDepartment, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "LIST TERRITORY": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateListTerritory(_ICOAView.DtCodes, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "LIST DIVISION": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateListDivision(_ICOAView.DtCodes, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "LIST DEPARTMENT": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanCreateListDepartment(_ICOAView.DtCodes, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "DELETE TERRITORY": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanDeleteTerritory(_ICOAView.TblChartOfAccountsTerritory, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "DELETE DIVISION": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanDeleteDivision(_ICOAView.TblChartOfAccountsDivision, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "DELETE DEPARTMENT": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanDeleteDepartment(_ICOAView.TblChartOfAccountsDepartment, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "EDIT TERRITORY": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUpdateTerritory(_ICOAView.TblChartOfAccountsTerritory, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "EDIT DIVISION": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUpdateDivision(_ICOAView.TblChartOfAccountsDivision, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "EDIT DEPARTMENT": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUpdateDepartment(_ICOAView.TblChartOfAccountsDepartment, _ICOAView.TblUser, _ICOAView.RefCompany.CompanyCode); break;

                   case "EXCEL TERRITORY": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUploadTerritory(_ICOAView.ExcelFile); break;

                   case "EXCEL DIVISION": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUploadDivision(_ICOAView.ExcelFile); break;

                   case "EXCEL DEPARTMENT": _ICOAView.CanDoTask = _ServiceUnit.COAService.CanUploadDepartment(_ICOAView.ExcelFile); break;
               }
           }
           catch (Exception ex)
           {
               _ICOAView.CanDoTask = false;
               this.NotifyInterface(ex.Message, false);
           }
       }

       #endregion
    }
}
