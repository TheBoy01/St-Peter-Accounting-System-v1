using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;

namespace SPASv1.Service.Rules
{
    public class CustomerRules : IRules<CustomerParams>
    {
        public CustomerRules()
        {
        }

        public bool CanCreate(CustomerParams entity)
        {
            if (entity.tblCustomer == null)
            {
                throw new Exception("Nothing to save.");
            }
            else if ((!String.IsNullOrWhiteSpace(entity.tblCustomer.Firstname) || !String.IsNullOrWhiteSpace(entity.tblCustomer.Lastname) ||
                !String.IsNullOrWhiteSpace(entity.tblCustomer.Middlename)) && String.IsNullOrWhiteSpace(entity.tblCustomer.CompanyName))
            {
                if (String.IsNullOrWhiteSpace(entity.tblCustomer.Firstname))
                {
                    throw new Exception("Please fill up information : Firstname.");
                }
                else if (String.IsNullOrWhiteSpace(entity.tblCustomer.Lastname))
                {
                    throw new Exception("Please fill up information : Lastname.");
                }
                else if (String.IsNullOrWhiteSpace(entity.tblCustomer.Middlename))
                {
                    throw new Exception("Please fill up information : Middlename.");
                }
            }
            else if (String.IsNullOrWhiteSpace(entity.tblCustomer.Firstname) && String.IsNullOrWhiteSpace(entity.tblCustomer.Lastname) &&
                String.IsNullOrWhiteSpace(entity.tblCustomer.Middlename) && String.IsNullOrWhiteSpace(entity.tblCustomer.CompanyName))
            {
                throw new Exception("Please fill up information : Company Name.");
            }
            else if ((!String.IsNullOrWhiteSpace(entity.tblCustomer.Firstname) || !String.IsNullOrWhiteSpace(entity.tblCustomer.Lastname) ||
                !String.IsNullOrWhiteSpace(entity.tblCustomer.Middlename)) && !String.IsNullOrWhiteSpace(entity.tblCustomer.CompanyName))
            {
                throw new Exception("Please fill up Company Name or Detailed name ONLY.");
            }
            else if (entity.ListRefDepartment.Where(a => a.DeptCode == entity.tblCustomer.BranchCode).Count() <= 0)
            {
                throw new Exception("Invalid Department Code.");
            }

            //if (String.IsNullOrWhiteSpace(entity.tblCustomer.CustomerCode))
            //{
            //    throw new Exception("Missing Customer code.");
            //}
            //else
            //{
            //    if (String.IsNullOrWhiteSpace(entity.tblCustomer.CustomerID))
            //    {
            //        if (entity.ListTblCustomer.Where(a => a.CustomerCode == entity.tblCustomer.CustomerCode).Count() > 0)
            //        {
            //            throw new Exception("Customer code is already in used.");
            //        }
            //    }
            //    else
            //    {
            //        if (entity.ListTblCustomer.Where(a => a.CustomerID != entity.tblCustomer.CustomerID && a.CustomerCode == entity.tblCustomer.CustomerCode).Count() > 0)
            //        {
            //            throw new Exception("Customer code is already in used.");
            //        }
            //    }
            //}

            return true;
        }

        public bool CanRead(CustomerParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(CustomerParams entity)
        {
            if (entity.tblCustomer == null)
            {
                throw new Exception("Nothing to edit.");
            }

            if (entity.tblCustomer.Active == false)
            {
                throw new Exception("Customer was already removed.");
            }

            return true;
        }

        public bool CanDelete(CustomerParams entity)
        {
            if (entity.tblCustomer == null)
            {
                throw new Exception("Nothing to delete.");
            }

            if (entity.tblCustomer.Active == false)
            {
                throw new Exception("Customer was already removed.");
            }

            return true;
        }
    }
}
