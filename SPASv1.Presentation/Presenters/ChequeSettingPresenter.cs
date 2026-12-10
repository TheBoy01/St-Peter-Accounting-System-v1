using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.IO;
using SPASv1.Domain.Models;

namespace SPASv1.Presentation.Presenters
{
    public class ChequeSettingPresenter
    {
        IChequeAssignView _IChequeAssignView;
        private ServiceUnit _ServiceUnit;


        public ChequeSettingPresenter(IChequeAssignView IChequeAssignView)
        {
            this._IChequeAssignView = IChequeAssignView;
            _ServiceUnit = new ServiceUnit();
            Change += IChequeAssignView.GetMessage;
        }

        private event EventHandler<ChangeEventArgs> Change;

        private void OnChange(ChangeEventArgs e)
        {
            if (Change != null)
            {
                Change(this, e);
            }
        }

        private void NotifyInterface(string message, bool success)
        {
            OnChange(new ChangeEventArgs { Message = message, Success = success });

        }

        public void GetBankAccountsByAcctNo()
        {
            _IChequeAssignView.TaskLoadingMsg = "Fetching Data";
            _IChequeAssignView.TaskLoadingValue = 50;
            _IChequeAssignView.qryBankinfoList = _ServiceUnit.ChequeAssignService.GetBankAccountsByAcctNo(_IChequeAssignView.BankAcctNo);
        }

        public void CanCreateAssignCheck()
        {
            try
            {

                _IChequeAssignView.TaskLoadingMsg = "Checking Details";
                _IChequeAssignView.TaskLoadingValue = 50;
                _IChequeAssignView.CanCreate = _ServiceUnit.ChequeAssignService.CanCreateCheckSeries(_IChequeAssignView.qryNewAssignCheck);
            }
            catch (Exception e)
            {
                _IChequeAssignView.TaskLoadingMsg = "Checking Failed";
               _IChequeAssignView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateChequeAssign()
        {
            try
            {
                _IChequeAssignView.TaskLoadingMsg = "Creating Cheque";
                _IChequeAssignView.TaskLoadingValue = 50;
                _ServiceUnit.ChequeAssignService.CreateCheckSeries(_IChequeAssignView.qryNewAssignCheck,_IChequeAssignView.EmpCode);
            }
            catch (Exception e)
            {
                _IChequeAssignView.TaskLoadingMsg = "Creating Failed";
                _IChequeAssignView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void GetActiveAssignedCheckByAcctNo()
        {
            _IChequeAssignView.TaskLoadingMsg = "Fetching Data";
            _IChequeAssignView.TaskLoadingValue = 50;
            _IChequeAssignView.TblAssignCheck_List = _ServiceUnit.ChequeAssignService.GetAssignedCheckByBankAcctNo(_IChequeAssignView.BankAcctNo, _IChequeAssignView.TypeOfPayment);
        }

        public void UploadTrackingNo()
        {
            try
            {
                _IChequeAssignView.TaskLoadingMsg = "Uploading Tracking No";
                for (int i = 0; i < _IChequeAssignView.TblCheckTracking_List.Count; i++)
                {
                    _IChequeAssignView.TaskLoadingMsg = "Uploading Tracking No " + ((i * 100) / _IChequeAssignView.TblCheckTracking_List.Count);

                    _IChequeAssignView.TblCheckTracking_List[i].AuditUser = _IChequeAssignView.EmpCode;
                    _ServiceUnit.ChequeAssignService.CreateTrackingNo(_IChequeAssignView.TblCheckTracking_List[i]);
                }
                this.NotifyInterface("Uploading success!", true);
                _IChequeAssignView.CanUpload = true;
            }
            catch (Exception ex)
            {
                _IChequeAssignView.CanUpload = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanUploadTrackingNo()
        {
            try
            {
                _IChequeAssignView.TaskLoadingValue = 0;
                _IChequeAssignView.TaskLoadingMsg = "Checking Excel Data";
                IList<TblCheckTracking> _TblCheckTrackingList = new List<TblCheckTracking>();
                int _CountTrackingNo = 0;
                //int _CountPaymentNo = 0;

                DataTable _dtList = _ServiceUnit.ChequeAssignService.ReadExcelFileToDataTable(_IChequeAssignView.ExcelPath);

                for (int i = 0; i < _dtList.Rows.Count; i++)
                {
                    TblCheckTracking _TblCheckTracking = new TblCheckTracking();
                    if (string.IsNullOrEmpty(_dtList.Rows[i][0].ToString()) || string.IsNullOrEmpty(_dtList.Rows[i][1].ToString()))
                    {
                        break;
                    }
                    else
                    {
                        //Checking for payments with tracking no
                        _CountTrackingNo++;
                        for (int col = 2; col < _dtList.Columns.Count; col++)
                        {
                            _TblCheckTracking = new TblCheckTracking();
                            _TblCheckTracking.TrackingNo = _dtList.Rows[i][0].ToString();
                            _TblCheckTracking.CheckDate = Convert.ToDateTime(_dtList.Rows[i][1].ToString());

                            if (string.IsNullOrEmpty(_dtList.Rows[i][col].ToString()))
                            {
                                break;
                            }

                            _TblCheckTracking.PaymentNo = _dtList.Rows[i][col].ToString().TrimStart().TrimEnd().PadLeft(10, '0');

                            _IChequeAssignView.CanUpload = _ServiceUnit.ChequeAssignService.CanUploadTrackingNo(_TblCheckTracking);

                            if (!_IChequeAssignView.CanUpload)
                            {
                                break;
                            }
                              
                            _TblCheckTrackingList.Add(_TblCheckTracking);
                            //_CountPaymentNo++;
                        }
                    }

                    _IChequeAssignView.TaskLoadingMsg = "Checking Details " + ((i * 100) / _dtList.Rows.Count);
                }

                if (_TblCheckTrackingList.Count <= 0)
                {
                    _IChequeAssignView.CanUpload = false;
                    throw new Exception("Empty excel details.");
                }

                _IChequeAssignView.TrackingNoUploaded = _CountTrackingNo;
                _IChequeAssignView.PaymentNoUploaded = _TblCheckTrackingList.Count();
                _IChequeAssignView.TblCheckTracking_List = _TblCheckTrackingList.ToList();
            }
            catch (Exception ex)
            {
                _IChequeAssignView.CanUpload = false;
                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
