using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EJERCICIOSASP2
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // El valor ya está validado como un entero entre 0 y 10
                int reorderLevel = int.Parse(txtReorderLevel.Text);

                // Aquí tu lógica para guardar...
            }
        }
    }
}