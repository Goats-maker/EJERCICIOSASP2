using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EJERCICIOSASP2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Verifica que todos los validadores de la página pasaron
            if (Page.IsValid)
            {
                // Aquí obtienes el valor ingresado
                string price = txtPrice.Text;

                // Tu lógica para guardar en la base de datos iría aquí
                // Ejemplo: GuardarPrecio(price);
            }
        }
    }
}