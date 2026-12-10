using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefDepartmentRepository
    {
        private DBContext _compContext;
        StringBuilder sb;

        public IList<RefDepartment> ReadRefDepartments()
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<RefDepartment>("select * from RefDepartment").ToList();
                return qry;
            }
        }

        public IList<qryDeptSegment> LookUpSegment(string Department)
        {
            sb = new StringBuilder();

            sb.Append("Select Dept.DeptCode, Dept.DeptDesc, Div.DivisionCode as [DivCode], Div.DivisionDesc as [DivDesc], Ter.TerritoryCode as [TerCode], Ter.TerritoryDesc as [TerDesc] from RefDepartment Dept ");
            sb.Append("INNER JOIN RefDivision Div ON Dept.DivisionCode = Div.DivisionCode ");
            sb.Append("INNER JOIN RefTerritory Ter ON Div.TerritoryCode = Ter.TerritoryCode ");
            sb.Append("where Dept.DeptDesc like '%" + Department + "%'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryDeptSegment>(sb.ToString()).ToList();
            }
        }

        public string CheckDepartment(string DeptCode)
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<string>("select DeptDesc from RefDepartment where DeptCode='" + DeptCode + "'").FirstOrDefault();
                return qry;
            }
        }

        public string CheckDeptDivTerByDeptDivTer(string DeptCode, string DeptDesc, string DivDesc, string TerDesc)
        {
            sb = new StringBuilder();
            sb.Append("select a.DeptCode from RefDepartment a");
            sb.Append(" Inner join RefDivision b ON a.DivisionCode = b.DivisionCode");
            sb.Append(" Inner Join RefTerritory c On b.TerritoryCode = c.TerritoryCode");
            sb.Append(" where a.DeptCode = '" + DeptCode + "' and a.DeptDesc= '" + DeptDesc + "' and b.DivisionDesc='" + DivDesc + "' and c.TerritoryDesc= '" + TerDesc + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
