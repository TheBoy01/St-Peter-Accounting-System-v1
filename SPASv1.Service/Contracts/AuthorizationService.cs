using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Service.Rules;

namespace SPASv1.Service.Contracts
{
    public class AuthorizationService
    {
        private RepositoryUnit _repo;
        private AuthorizationRules _rule;

        public AuthorizationService()
        {
            _rule = new AuthorizationRules();
            _repo = new RepositoryUnit();
        }

        public void Create(TblAuthorizationHdr entity)
        {
            _repo.TblAuthorizationHdrRepository.Create(entity);
        }

        public void Update(RefBatchNo entity)
        {
            _repo.RefBatchNoRepository.Update(entity);
        }

        public bool canCreate(TblAuthorizationHdr TblAuthorizationHdr)
        {
            return _rule.CanCreate(TblAuthorizationHdr);
        }

        public bool isExists(RefBatchNo RefBatchNo)
        {            
            return _rule.isExists(_repo.RefBatchNoRepository.Read(RefBatchNo.SourceDoc, RefBatchNo.ReportYear));
        }

        public void Create(RefBatchNo refBatchNo)
        {
            _repo.RefBatchNoRepository.Create(refBatchNo);
        }

        public RefBatchNo Read(string reportCode, int reportYear)
        {
            return _repo.RefBatchNoRepository.Read(reportCode, reportYear);
        }

        public string GenerateBatchNo(RefBatchNo RefBatchNo)
        {
            return _repo.RefBatchNoRepository.GenerateBatchNo(RefBatchNo);
        }
    }
}
