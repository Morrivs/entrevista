using ApiVideojuegos.Application.DTOs;
using ApiVideojuegos.Application.Interfaces;
using ApiVideojuegos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiVideojuegos.Application.Services
{
    public class VideojuegoService : IVideojuegoService
    {
        private readonly IVideojuegoRepository _repository;

        public VideojuegoService(IVideojuegoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<VideojuegoReadDto>> GetAllAsync()
        {
            var videojuegos = await _repository.GetAllAsync();
            return videojuegos.Select(v => new VideojuegoReadDto(
                v.Id,
                v.Titulo,
                v.Plataforma,
                v.Genero,
                v.Precio,
                v.FechaLanzamiento
            ));
        }

        public async Task<VideojuegoReadDto?> GetByIdAsync(int id)
        {
            var v = await _repository.GetByIdAsync(id);
            if (v == null) return null;

            return new VideojuegoReadDto(v.Id, v.Titulo, v.Plataforma, v.Genero, v.Precio, v.FechaLanzamiento);
        }

        public async Task<VideojuegoReadDto> CreateAsync(CreateVideojuegoDto dto)
        {
            var nuevoJuego = new Videojuego(dto.Titulo, dto.Plataforma, dto.Genero, dto.Precio, dto.FechaLanzamiento);
            await _repository.AddAsync(nuevoJuego);

            return new VideojuegoReadDto(
                nuevoJuego.Id,
                nuevoJuego.Titulo,
                nuevoJuego.Plataforma,
                nuevoJuego.Genero,
                nuevoJuego.Precio,
                nuevoJuego.FechaLanzamiento
            );
        }

        public async Task<bool> UpdateAsync(int id, UpdateVideojuegoDto dto)
        {
            var juego = await _repository.GetByIdAsync(id);
            if (juego == null) return false;

            juego.ActualizarInformacion(dto.Titulo, dto.Plataforma, dto.Genero, dto.Precio, dto.FechaLanzamiento);
            await _repository.UpdateAsync(juego);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var juego = await _repository.GetByIdAsync(id);
            if (juego == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
