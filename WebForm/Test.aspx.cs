using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebForm
{
    public partial class Test : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var x = "100";
            if(!IsPostBack)
            {
                ViewState["count"] = x;
                ViewState["count2"] = x;
                Label1.Text = (string)ViewState["count"];
                Label2.Text = (string)ViewState["count2"];
            }

        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            
            int count1 = Int32.Parse((string)ViewState["count"]);
            count1++;
            ViewState["count"] = count1.ToString();

            int count2 = Int32.Parse((string)ViewState["count2"]);
            count2--;
            ViewState["count2"] = count2.ToString();

            Label1.Text = (string)ViewState["count"];
            Label2.Text = (string)ViewState["count2"];
        }
    }
}