using ApiVideojuegos.Application.Interfaces;
using ApiVideojuegos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiVideojuegos.Infrastructure.Repository
{
    public class VideojuegoRepository : IVideojuegoRepository
    {
        private readonly AppDbContext _context;

        public VideojuegoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Videojuego>> GetAllAsync()
        {
            return await _context.Videojuegos.AsNoTracking().ToListAsync();
        }

        public async Task<Videojuego?> GetByIdAsync(int id)
        {
            return await _context.Videojuegos.FindAsync(id);
        }

        public async Task AddAsync(Videojuego videojuego)
        {
            await _context.Videojuegos.AddAsync(videojuego);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Videojuego videojuego)
        {
            _context.Videojuegos.Update(videojuego);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var juego = await GetByIdAsync(id);
            if (juego != null)
            {
                juego.MarcarComoEliminado();
                _context.Videojuegos.Update(juego);
                await _context.SaveChangesAsync();
            }
        }
    }
}
