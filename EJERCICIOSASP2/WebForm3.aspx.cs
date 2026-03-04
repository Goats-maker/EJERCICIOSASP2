using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EJERCICIOSASP2
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Primero verificamos si todos los validadores pasaron
            if (Page.IsValid)
            {
                // Extraemos los valores de los TextBox
                string zipCode = txtZipCode.Text;
                string phone = txtPhone.Text;
                string email = txtEmailAddress.Text;
                string password = txtPassword.Text;

                // Aquí puedes agregar la lógica para guardar en una base de datos
                // Por ahora, mostraremos un mensaje de éxito (puedes usar un Label para esto)
                Response.Write("<script>alert('¡Datos guardados con éxito!');</script>");

                // Ejemplo de cómo limpiar los campos después de guardar
                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            txtZipCode.Text = "";
            txtPhone.Text = "";
            txtEmailAddress.Text = "";
            txtPassword.Text = "";
        }
    }
    
}