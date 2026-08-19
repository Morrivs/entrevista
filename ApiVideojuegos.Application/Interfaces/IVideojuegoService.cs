using ApiVideojuegos.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiVideojuegos.Application.Interfaces
{
    public interface IVideojuegoService
    {
        Task<IEnumerable<VideojuegoReadDto>> GetAllAsync();
        Task<VideojuegoReadDto?> GetByIdAsync(int id);
        Task<VideojuegoReadDto> CreateAsync(CreateVideojuegoDto dto);
        Task<bool> UpdateAsync(int id, UpdateVideojuegoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
