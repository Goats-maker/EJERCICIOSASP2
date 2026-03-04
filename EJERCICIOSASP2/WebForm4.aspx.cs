using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EJERCICIOSASP2
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cuvCategory_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // Obtenemos el valor que el usuario escribió
            string categoria = args.Value.Trim();

            // Validamos que sea una de las tres opciones permitidas
            if (categoria == "Clothing" || categoria == "Footwear" || categoria == "Accessories")
            {
                args.IsValid = true; // Es válido
            }
            else
            {
                args.IsValid = false; // No es válido, mostrará el mensaje de error
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Tu lógica para guardar el dato txtCategory.Text
            }
        }
    }
}