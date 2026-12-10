using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class WitheldTaxRules : IRules<WitheldTaxParams> 
    {

        ServiceUnit _ServiceUnit;

        public WitheldTaxRules()
        {
            _ServiceUnit = new ServiceUnit();
        }

        public bool CanPrint(WitheldTaxParams entity)
        {
            bool isvld = true;

            //if (string.IsNullOrEmpty(entity.IsAuthorized) && string.IsNullOrWhiteSpace(entity.IsAuthorized))
            //{
            //    if (entity.IsPrintedForm2307List.Count == entity.SelectedInvoiceList.Count)
            //    {
            //        isvld = false;
            //        throw new Exception("Only authorize user can re-print all selected invoice.");
   
            //    }
            //    else
            //    {
            //        if (entity.IsPrintedForm2307List.Count > 0)
            //        {
            //            var result = string.Join(",", entity.IsPrintedForm2307List);
            //            throw new Exception("Only authorize user can re-print this invoice " + result + ".");
            //        }
            //    }
            //}

            return isvld;
        }

        public bool CanCreate(WitheldTaxParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanRead(WitheldTaxParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(WitheldTaxParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(WitheldTaxParams entity)
        {
            throw new NotImplementedException();
        }
    }
}
