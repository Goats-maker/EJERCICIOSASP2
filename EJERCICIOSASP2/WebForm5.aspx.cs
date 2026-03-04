using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EJERCICIOSASP2
{
    public partial class WebForm5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Verificamos si la validación del lado del servidor fue exitosa
            if (Page.IsValid)
            {
                // 2. Si es válido, procedemos con la lógica (ej. guardar en DB)
                string zipCode = txtZipCode.Text;
                string phone = txtPhone.Text;

                // Aquí iría tu lógica de guardado
                // Response.Write("¡Datos guardados con éxito!");
            }
            else
            {
                // Si no es válido, ASP.NET mostrará automáticamente 
                // los errores en el ValidationSummary.
            }
        }
    }
    
}