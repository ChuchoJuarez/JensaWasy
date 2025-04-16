using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TrazabilidadJansa.app
{
    public partial class ScanGenerate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected string GetFileVersion(string filePath)
        {
            string serverPath = Server.MapPath(filePath);
            if (System.IO.File.Exists(serverPath))
            {
                return System.IO.File.GetLastWriteTime(serverPath).ToString("yyyyMMddHHmmss");
            }
            return "000000000000";
        }
    }
}