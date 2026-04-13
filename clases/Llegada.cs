using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.Data.SqlClient;
using System.Data;
using TrazabilidadJansa.clases;
using System.Configuration;

public class Llegada
{
    public string NumOperacion { get; set; }
    public string Caja { get; set; }
    public string NumVehiculoTrk { get; set; }
    public int? TipoVehiculo { get; set; } = 0;
    public int Linea { get; set; }
    public string Nombre_Chofer { get; set; }
    public int Pallets { get; set; }
    public int PatioID { get; set; }
    public int Dock { get; set; }
    public bool EsDirecto { get; set; }
    public bool Vacia { get; set; }
    public Guias[] Guias { get; set; }
    public string LicenciaChofer { get; set; }
    public string TelChofer { get; set; }
    public int Umc { get; set; }
    public int Motivo { get; set; }
    public string Placas_Caja { get; set; }
    public string Placas_truck { get; set; }
    public string Sello { get; set; }
    public Llegada_files[] FilesLlegada { get; set; }
    public string OC { get; set; } = "";
    public int User { get; set; } = 0;
    public int Id { get; set; } =  0;
    public int Del { get; set; } = 0;
}
