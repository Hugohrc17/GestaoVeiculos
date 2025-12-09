using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;
using GestãoCarros.Services.Venda;
using GestãoCarros.Services.Veiculos;
using GestãoCarros.Services.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestãoCarros.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class VendaController : Controller
    {
        private readonly VendaService _vendaService;
        private readonly VeiculoService _veiculoService;
        private readonly UsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public VendaController(
            VendaService vendaService, 
            VeiculoService veiculoService, 
            UsuarioService usuarioService, 
            IMapper mapper)
        {
            _vendaService = vendaService;
            _veiculoService = veiculoService;
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        [HttpGet("{concessionariaId}/count")]
        [Authorize]
        public async Task<IActionResult> ContarClientes(Guid concessionariaId)
        {
            var vendas = await _vendaService.ObterPorConcessionariaAsync(concessionariaId);
            var totalVendas = vendas.Count();
            return Ok(new { count = totalVendas });
        }

        [HttpGet]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> ObterTodos()
        {
            var vendas = await _vendaService.ObterTodosAsync();
            return Ok(vendas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var venda = await _vendaService.ObterPorIdAsync(id);
            if (venda == null)
                return NotFound();

            var vendaDto = _mapper.Map<VendaDto>(venda);
            return Ok(vendaDto);
        }

        [HttpGet("concessionaria/{concessionariaId}")]
        public async Task<IActionResult> ObterPorConcessionaria(Guid concessionariaId)
        {
            var vendas = await _vendaService.ObterPorConcessionariaAsync(concessionariaId);
            return Ok(vendas);
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> ObterPorUsuario(Guid usuarioId)
        {
            var vendas = await _vendaService.ObterPorUsuarioAsync(usuarioId);
            return Ok(vendas);
        }

        [HttpPost]
      //  [Authorize(Roles = "Admin,AdminInterno,Vendedor")]
        public async Task<IActionResult> Adicionar([FromBody] VendaDto vendaDto)
        {
            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;
            if (string.IsNullOrEmpty(concessionariaId))
                return Unauthorized("ConcessionariaId não encontrada no token.");

            var venda = await _vendaService.AdicionarAsync(vendaDto, Guid.Parse(concessionariaId));
            if (venda == null)
                return BadRequest("Não foi possível adicionar a venda.");

            return Ok(venda);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> Atualizar(Guid id, VendaDto vendaDto)
        {
            var venda = await _vendaService.ObterPorIdAsync(id);
            if (venda == null)
                return NotFound();

            var atualizada = _mapper.Map(vendaDto, venda);
            await _vendaService.AtualizarAsync(id, atualizada);
            return Ok(atualizada);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var venda = await _vendaService.ObterPorIdAsync(id);
            if (venda == null)
                return NotFound();

            await _vendaService.ExcluirAsync(id);
            return NoContent();
        }


        [HttpGet]
        [Route("/Venda")]
        public async Task<IActionResult> Index()
        {
            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;
            if (string.IsNullOrEmpty(concessionariaId))
                return RedirectToAction("LoginView", "Usuario");

            var vendas = await _vendaService.ObterPorConcessionariaAsync(Guid.Parse(concessionariaId));
            return View("~/Views/Venda/Index.cshtml", vendas);
        }

        [HttpGet]
        [Route("/Venda/Create")]
        public async Task<IActionResult> Create()
        {
            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;
            if (string.IsNullOrEmpty(concessionariaId))
                return RedirectToAction("LoginView", "Usuario");

            ViewBag.Veiculos = await _veiculoService.ObterPorConcessionariaAsync(Guid.Parse(concessionariaId));
            ViewBag.Usuarios = await _usuarioService.ObterTodosAsync();

            return View("~/Views/Venda/Create.cshtml", new VendaDto());
        }
    }
}
