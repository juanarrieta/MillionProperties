using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MillionProperties.Api.Application.Services;

//Representa los adaptadores. Rutas expuestas.
[ApiController]
[Route("api/property")]
public class ControllerProperty : ControllerBase {
    private readonly ServiceProperty service;

    public ControllerProperty(ServiceProperty serviceProp) {
        service = serviceProp;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string name, [FromQuery] string address, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice) {
        var properties = await service.GetProperties(name, address, minPrice, maxPrice);
        return Ok(properties);
    }
}