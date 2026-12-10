using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class MISPRules : IRules<MISPParams>
    {
        MISPService _MISPService;

        public MISPRules()
        {
            _MISPService = new MISPService();
        }

        public bool CanCreate(MISPParams entity)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(entity.CheckName) && string.IsNullOrWhiteSpace(entity.CheckName))
            {
                throw new Exception("Check Name is invalid");
            }

            if (entity.CheckDate.Date < DateTime.Now.Date)
            {
                throw new Exception("Check Date must be greater than today");
            }

            if (entity.CheckName.Count() > 75)
            {
                 throw new Exception("Check Name exceeds characters limit");
            }

            return isvld;
        }

        public bool CanRead(MISPParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(MISPParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(MISPParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanProcess(MISPParams entity)
        {
            bool isvld = true;

            if (entity.CheckedRows <= 1)
            {
                throw new Exception("You must select more than 1 invoices");
            }

            if (entity.InvalidClassIDAndFOP)
            {
                throw new Exception("All Form of Payment, Sub class and Check Name selected must be the same.");
            }

            if (entity.InvalidFOPinGrid)
            {
                throw new Exception("Selected Type Of Payment is Invalid. Please use Check Voucher only.");
            }

            return isvld;
        }
    }
}
