using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;
using GestãoCarros.Services.Fabricantes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestãoCarros.Controllers;

[ApiController]
[Route("[controller]")]
public class FabricanteController : Controller
{
    private readonly FabricanteService _fabricanteService;
    private readonly IMapper _mapper;

    public FabricanteController(FabricanteService fabricanteService, IMapper mapper)
    {
        _fabricanteService = fabricanteService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var fabricantes = await _fabricanteService.ObterTodosAsync();
        return View(fabricantes);
    }

    [HttpGet("obter-todos")]
    [AllowAnonymous]
    public async Task<IActionResult> ObterTodos()
    {
        var fabricantes = await _fabricanteService.ObterTodosAsync();
        return Json(fabricantes);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View("~/Views/Fabricante/Create.cshtml");
    }

    [HttpPost("Create")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] FabricanteDto fabricanteDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _fabricanteService.AdicionarAsync(fabricanteDto);
        return Ok();
    }

    [HttpGet]
    [Route("/Fabricante/Edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var fabricante = await _fabricanteService.ObterPorIdAsync(id);
        if (fabricante == null)
            return NotFound();

        var dto = _mapper.Map<FabricanteDto>(fabricante);
        return View("~/Views/Fabricante/Edit.cshtml", dto);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var fabricante = await _fabricanteService.ObterPorIdAsync(id);
        return Json(fabricante);
    }

    [HttpPost]
    [Route("/Fabricante/Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [FromBody] FabricanteDto fabricanteDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var fabricante = _mapper.Map<Fabricante>(fabricanteDto);
        await _fabricanteService.AtualizarAsync(id, fabricante);

        return Ok();
    }

    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var fabricante = await _fabricanteService.ObterPorIdAsync(id);
        if (fabricante == null)
        {
            return NotFound();
        }

        await _fabricanteService.ExcluirAsync(id);
        return Ok();
    }
}
