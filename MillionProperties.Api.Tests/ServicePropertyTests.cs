using NUnit.Framework;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MillionProperties.Api.Application.Services;
using MillionProperties.Api.Domain.Interfaces; 
using MillionProperties.Api.Domain.Entities;   

namespace MillionProperties.Api.Tests
{
    public class ServicePropertyTests
    {
        private Mock<IProperty> _mockRepo;
        private ServiceProperty _service;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IProperty>();

            // Configura el mock para devolver una lista simulada
            _mockRepo.Setup(r => r.GetProperties("La casa de las lomas", null, null, null))
                     .ReturnsAsync(new List<Property>
                     {
                         new Property { Name = "La casa de las lomas", Address = "Calle 123", Price = 500000 }
                     });

            _service = new ServiceProperty(_mockRepo.Object);
        }

        [Test]
        public async Task GetProperties()
        {
            var result = await _service.GetProperties("La casa de las lomas", null, null, null);

            TestContext.WriteLine($"Prueba ejecutada: GetProperties");
            TestContext.WriteLine($"Cantidad de propiedades encontradas: {result.Count}");
            TestContext.WriteLine($"Nombre de la primera propiedad: {result[0].Name}");

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("La casa de las lomas", result[0].Name);
        }
    }
}