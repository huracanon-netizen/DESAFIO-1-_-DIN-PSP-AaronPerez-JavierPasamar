using App1_Gestion_Escape_Rooms.Models;
using System.Collections.ObjectModel;

namespace App1_Gestion_Escape_Rooms.Data
{
    // Repositorio generico para insertar, modificar, borrar y cargar cualquier tabla
    public class GenericRepository<T> where T : class
    {
        private readonly EscapeRoomsContext _context;

        public GenericRepository(EscapeRoomsContext context)
        {
            _context = context;
        }

        public ObservableCollection<T> GetAll()
        {
            return new ObservableCollection<T>(_context.Set<T>().ToList());
        }

        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }
    }
}
