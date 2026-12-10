using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Service.Utilities;

namespace SPASv1.Service.Contracts
{
    public class TFWithdrawalRptService
    {
        private RepositoryUnit _repo;

        public TFWithdrawalRptService()
        {
            _repo = new RepositoryUnit();
        }

        public IList<RefPaymentRequestType> getPaymentRequestType()
        {
            return _repo.RefPaymentRequestTypeRepository.GetSummaryRptType();
        }

        public Decimal getTotalSaved(String type, DateTime Start, DateTime End)
        {
            return _repo.TblDataSourceHdrRepository.GetTFTotalSaved(Start, End, type);

            //switch (type.ToUpper())
            //{
            //    case "CSP": return _repo.TblCSPHdrRepository.GetCSPTotalSaved(Start, End);

            //    case "ROP": return _repo.TblDataSourceHdrRepository.GetROPTotalSaved(Start, End);

            //    case "CSV": return _repo.TblDataSourceHdrRepository.GetCSVTotalSaved(Start, End);

            //    default: return 0;
            //}
        }

        public DataTable getCSPDetails(DateTime Start, DateTime End, String Userview)
        {
            return Utility.ToDataTable<TmpTFCSPReport>(_repo.TblCSPHdrRepository.GetCSPSummary(Start, End, Userview));
        }

        public DataTable getCSVSPFCDetails(DateTime Start, DateTime End, String Userview)
        {
            return Utility.ToDataTable<TmpTFCSVReport>(_repo.TblDataSourceHdrRepository.GetCSVSPFCReport(Start, End, Userview));
        }

        public DataTable getCSVDetails(DateTime Start, DateTime End, String Userview)
        {
            return Utility.ToDataTable<TmpTFCSVReport>(_repo.TblDataSourceHdrRepository.GetCSVTFReport(Start, End, Userview));
        }

        public DataTable getCABDetails(DateTime Start, DateTime End, String Userview)
        {
            return Utility.ToDataTable<TmpTFCABReport>(_repo.TblDataSourceHdrRepository.GetCABTFReport(Start, End, Userview));
        }

        public DataTable getUSBDetails(DateTime Start, DateTime End, String Userview)
        {
            return Utility.ToDataTable<TmpTFUSBReport>(_repo.TblDataSourceHdrRepository.GetUSBTFReport(Start, End, Userview));
        }

        public DataTable getROPDetails(DateTime Start, DateTime End, String Userview)
        {
            return Utility.ToDataTable<TmpTFROPReport>(_repo.TblDataSourceHdrRepository.GetROPSummary(Start, End, Userview));
        }
    }
}
