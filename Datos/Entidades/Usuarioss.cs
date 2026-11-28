using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurante.Datos.Entidades
{
    public class Usuarioss
    {
        public int id {  get; set; }
        public string usuario { get; set; }
        public string contraseña { get; set; }

        //relacion con la tabla roles

        public int RolesId { get; set; }
        public Roless Roles { get; set; }
    }
}
