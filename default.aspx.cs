using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using TrazabilidadJansa.clases;
using System.Data;

namespace TrazabilidadJansa
{
    public partial class _default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario User = new Usuario();
            DataTable Sesion;
            if (Page.IsPostBack)
            {
                if (Request.Form["btnLogIn"] != null)
                {
                    User.StrTipoLog = 0;
                    User.StrPassword = txtPassword.Value;
                    User.StrUsuarioName = txtUsername.Value;
                    User.StrCompanycode = CompanyCode.Value;
                    //  User.StrNombreUsuario = txtusername.Value;
                    Sesion = MetodosDB.LoginForms(User, false);
                    if (Sesion.Rows.Count > 0)
                    {
                        if (Sesion.Rows[0]["Exito"].ToString() == "0")
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "MensajeToast", "MensajeToast('Atencion','" + Sesion.Rows[0]["Descripcion"].ToString() + "','warning');", true);
                        }
                        else
                        {
                            Sesion = MetodosDB.LoginForms(User, true);
                            HttpCookie userInfo = new HttpCookie("JensaCookie");
                            userInfo.Expires = DateTime.Now.AddHours(24);
                            foreach (DataRow S in Sesion.Rows)
                            {
                                foreach (DataColumn C in Sesion.Columns)
                                {
                                    userInfo[C.ColumnName] = S[C].ToString();
                                }
                            }
                            Response.Cookies.Add(userInfo);
                            FormsAuthentication.SetAuthCookie(txtUsername.Value, false);
                            if (User.StrCompanycode.Length > 0)
                            {
                                Response.Redirect("app/ConfigCliente.aspx", true);
                            }
                            else
                            {
                                if (int.Parse(Sesion.Rows[0]["Tipo"].ToString()) < 4)
                                {
                                    FormsAuthentication.RedirectFromLoginPage(txtPassword.Value.ToString(), false);
                                }
                                else
                                {
                                    if (int.Parse(Sesion.Rows[0]["Area"].ToString()) == 6)
                                    {
                                        Response.Redirect("app/Entradas.aspx", true);
                                    }
                                    else if(int.Parse(Sesion.Rows[0]["Area"].ToString()) > 6)
                                    {
                                        Response.Redirect("app/Llegadas.aspx", true);
                                    }
                                    else {
                                        FormsAuthentication.RedirectFromLoginPage(txtPassword.Value.ToString(), false);
                                    }
                                }

                            }
                        }

                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MensajeToast", "MensajeToast('Atencion','Acceso invalido favor de verificar','warning');", true);
                    }

                }
            }
        }

    }
}
