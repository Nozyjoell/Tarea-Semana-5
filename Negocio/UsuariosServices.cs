using Restaurante.Datos;
using Restaurante.Datos.Entidades;
using Restaurante.Migrations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurante.Negocio
{
    public class UsuariosServices
    {
        private readonly RestauranteDdbContext _dbContext = new RestauranteDdbContext();

        public List<Usuarioss> todos()
        {
            return _dbContext.Usuarios.ToList();
        }

        public Usuarioss uno(int id)
        {
            return _dbContext.Usuarios.FirstOrDefault(p => p.id == id);
        }

        public bool insertar(Usuarioss usuarios)
        {
            try
            {
                _dbContext.Usuarios.Add(usuarios);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public bool editar(Usuarioss usuarios)
        {
            try
            {
                var usuariosExistente = _dbContext.Usuarios
                .FirstOrDefault(c => c.id == usuarios.id);

                if (usuariosExistente == null)
                {
                    MessageBox.Show("No se encontró el usuario.");
                    return false;
                }

                usuariosExistente.usuario = usuarios.usuario;
                usuariosExistente.contraseña = usuarios.contraseña;
                usuariosExistente.RolesId = usuarios.RolesId;
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool eliminar(int id)
        {
            try
            {
                var user = _dbContext.Usuarios.FirstOrDefault(p => p.id == id);
                _dbContext.Usuarios.Remove(user);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
