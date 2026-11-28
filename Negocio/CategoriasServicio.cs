using Restaurante.Datos;
using Restaurante.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurante.Negocio
{
    public class CategoriasServicio
    {
        private readonly RestauranteDdbContext _dbContext = new RestauranteDdbContext();

        public List<Categoriass> todos()
        {
            return _dbContext.Categorias.ToList();
        }

        public Categoriass uno(int id)
        {
            return _dbContext.Categorias.FirstOrDefault(p => p.id == id);
        }

        public bool insertar(Categoriass categorias)
        {
            try
            {
                _dbContext.Categorias.Add(categorias);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public bool editar(Categoriass categoria)
        {
            try
            {
                var categoriaExistente = _dbContext.Categorias
                .FirstOrDefault(c => c.id == categoria.id);

                if (categoriaExistente == null)
                {
                    MessageBox.Show("No se encontró la categoría.");
                    return false;
                }

                categoriaExistente.detalle = categoria.detalle;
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
                var cate = _dbContext.Categorias.FirstOrDefault(p => p.id == id);
                _dbContext.Categorias.Remove(cate);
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
