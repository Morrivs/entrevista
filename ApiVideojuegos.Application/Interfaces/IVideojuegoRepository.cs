using ApiVideojuegos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiVideojuegos.Application.Interfaces
{
    public interface IVideojuegoRepository
    {
        Task<IEnumerable<Videojuego>> GetAllAsync();
        Task<Videojuego?> GetByIdAsync(int id);
        Task AddAsync(Videojuego videojuego);
        Task UpdateAsync(Videojuego videojuego);
        Task DeleteAsync(int id);
    }
}
