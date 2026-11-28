using Restaurante.Datos;
using Restaurante.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurante.Negocio
{
    public class RolesServices
    {
        private readonly RestauranteDdbContext _dbContext = new RestauranteDdbContext();

        public List<Roless> todos()
        {
            return _dbContext.Roles.ToList();
        }

        public Roless uno(int id)
        {
            return _dbContext.Roles.FirstOrDefault(p => p.id == id);
        }

        public bool insertar(Roless roles)
        {
            try
            {
                _dbContext.Roles.Add(roles);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public bool editar(Roless roles)
        {
            try
            {
                var rolesExistente = _dbContext.Roles
                .FirstOrDefault(c => c.id == roles.id);

                if (rolesExistente == null)
                {
                    MessageBox.Show("No se encontró el rol.");
                    return false;
                }

                rolesExistente.detalle = roles.detalle;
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
                var rol = _dbContext.Roles.FirstOrDefault(p => p.id == id);
                _dbContext.Roles.Remove(rol);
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
