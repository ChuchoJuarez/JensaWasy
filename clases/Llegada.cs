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
    public string NumOperacion;
    public string NumVehiculo;
    public string NumVehiculoTrk;    
    public int TipoVehiculo;
    public int Linea;
    public string Nombre_Chofer;
    public int Pallets;
    public int PatioID;
    public int Dock;
    public bool EsDirecto;
    public bool Vacia;
    public Guias[] Guias;
    public string LicenciaChofer;
    public string TelChofer;
    public int Umc;
    public Llegada_files[] FilesLlegada;


}
