using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrazabilidadJansa.services
{
    /// <summary>
    /// Descripción breve de Jensa1
    /// </summary>
    public class Jensa1 : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("Hola a todos");
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}