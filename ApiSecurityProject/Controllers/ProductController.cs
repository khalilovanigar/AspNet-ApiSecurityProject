using ApiSecurityProject.DTOs;
using ApiSecurityProject.Services.Abstracts;
using Microsoft.AspNetCore.Mvc;

namespace ApiSecurityProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _service.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var result = _service.GetById(id);

        if (result == null)
            return NotFound("Product not found");

        return Ok(result);
    }

    [HttpPost]
    public IActionResult Add(ProductDto dto)
    {
        var result = _service.Add(dto);
        return Ok(result);
    }
}