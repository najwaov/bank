using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Data;
using System.Data.SqlClient;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service" in code, svc and config file together.
public class Service : IService
{
	SqlConnection con = new SqlConnection(@"server=NAJWA\SQLEXPRESS;database=project;Integrated Security=True");

	public int sum(int a, int b)
	{
		return a + b;
	}
	public string bal_check(string accno)
	{
		string se = "select balance_amount from accounttb where account_no='" + accno + "'";
		SqlCommand cmd = new SqlCommand(se, con);
		con.Open();
		SqlDataReader dr = cmd.ExecuteReader();
		string bal = "";
		while (dr.Read())
		{
			bal = dr["balance_amount"].ToString();
		}
		con.Close();
		return bal;

	}
    //public string upd_balance(string accno,string balance)
    //   {
    //	string se = "select balance_amount from accounttb where account_no='" + accno + "'";
    //	SqlCommand cmd = new SqlCommand(se, con);
    //	con.Open();
    //	string sel = cmd.ExecuteScalar().ToString();
    //	int s=Convert.ToInt32(sel);

    //	string upd="update accounttb set balance_amount"
    //   }

    public string upd_balance(string accno, string grandtotal)
    {
        try
        {
            con.Open();

            // Get current balance
            SqlCommand cmd1 = new SqlCommand("SELECT balance_amount FROM accounttb WHERE account_no=@accno", con);
            cmd1.Parameters.AddWithValue("@accno", accno);
            object result = cmd1.ExecuteScalar();

            if (result == null)
            {
                con.Close();
                return "0"; // Account not found
            }

            decimal currentBalance = Convert.ToDecimal(result);
            decimal amountToDeduct = Convert.ToDecimal(grandtotal);

            // Check for sufficient funds
            if (currentBalance < amountToDeduct)
            {
                con.Close();
                return "insufficient";
            }

            decimal newBalance = currentBalance - amountToDeduct;

            // Update the remaining balance
            SqlCommand cmd2 = new SqlCommand("UPDATE accounttb SET balance_amount=@newbal WHERE account_no=@accno", con);
            cmd2.Parameters.AddWithValue("@newbal", newBalance);
            cmd2.Parameters.AddWithValue("@accno", accno);

            int i = cmd2.ExecuteNonQuery();
            con.Close();

            if (i >= 1)
                return "success";
            else
                return "failed";
        }
        catch
        {
            if (con.State == System.Data.ConnectionState.Open)
                con.Close();
            return "error";
        }
    }

    public string GetData(int value)
	{
		return string.Format("You entered: {0}", value);
	}

	public CompositeType GetDataUsingDataContract(CompositeType composite)
	{
		if (composite == null)
		{
			throw new ArgumentNullException("composite");
		}
		if (composite.BoolValue)
		{
			composite.StringValue += "Suffix";
		}
		return composite;
	}
}
