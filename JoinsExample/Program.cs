using System;
using System.Data.SqlClient;
using System.Data;

namespace JoinsExample
{
    class Program
    {
        static void Main()
        {
            /* create reference variables */
            SqlConnection cn;
            SqlCommand cmd;
            SqlDataAdapter adp;
            DataSet ds;
            DataTable dt;
            DataRow drow;

            /* create objects */
            cn = new SqlConnection();
            cmd = new SqlCommand();
            adp = new SqlDataAdapter();
            ds = new DataSet();

            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=departmentsandemployeesdatabase";
            cmd.CommandText = "select * from employees inner join departments on employees.deptno=departments.deptno";
            cmd.Connection = cn;
            adp.SelectCommand = cmd;
//Here SqlDataAdapter open the connection and excute your Query and By using Fill method.it will assign the data to dataset.
            /* call methods */
            adp.Fill(ds);
            dt = ds.Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                drow = dt.Rows[i];

                object obj1, obj2, obj3, obj4, obj5, obj6;
                obj1 = drow["EmpID"];
                obj2 = drow["EmpName"];
                obj3 = drow["Salary"];
                obj4 = drow["DeptNo"];
                obj5 = drow["DeptName"];
                obj6 = drow["Loc"];

                int eid;
                string ename;
                decimal sal;
                int dno;
                string dname;
                string loc;

                eid = Convert.ToInt32(obj1);
                ename = Convert.ToString(obj2);
                sal = Convert.ToDecimal(obj3);
                dno = Convert.ToInt32(obj4);
                dname = Convert.ToString(obj5);
                loc = Convert.ToString(obj6);

                Console.WriteLine(eid + ", " + ename + ", " + sal + ", " + dno + ", " + loc);
            }

            Console.ReadKey();
        }
    }
}
/*
 * output
 * 101, John Doe, 55000, 1, New York
102, Jane Smith, 65000, 2, Los Angeles
103, Michael Johnson, 75000, 3, San Francisco
104, Sarah Davis, 45000, 4, Chicago
*/

