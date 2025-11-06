using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MillionProperties.Api.Domain.Entities;

//Representa los puertos de entrada y salida
namespace MillionProperties.Api.Domain.Interfaces
{
    public interface IProperty
    {
        Task<List<Property>> GetProperties(string name, string address, decimal? minPrice, decimal? maxPrice);
    }
}
