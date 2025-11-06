using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MillionProperties.Api.Domain.Entities;
using MillionProperties.Api.Domain.Interfaces;

//Representa la logica de la aplicacion
namespace MillionProperties.Api.Application.Services
{
    public class ServiceProperty
    {
        private readonly IProperty repository;

        public ServiceProperty(IProperty repo)
        {
            repository = repo;
        }

        public Task<List<Property>> GetProperties(string name, string address, decimal? minPrice, decimal? maxPrice)
        {
            return repository.GetProperties(name, address, minPrice, maxPrice);
        }
    }
}