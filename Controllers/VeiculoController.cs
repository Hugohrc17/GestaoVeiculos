using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;
using GestãoCarros.Services.Veiculos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestãoCarros.Controllers
{
    [Route("api/[controller]")]
    public class VeiculoController : Controller
    {
        private readonly VeiculoService _veiculoService;
        private readonly IMapper _mapper;

        public VeiculoController(VeiculoService veiculoService, IMapper mapper)
        {
            _veiculoService = veiculoService;
            _mapper = mapper;
        }


        [HttpGet("{concessionariaId}/todos")]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> ObterTodos(Guid concessionariaId)
        {
            var veiculos = await _veiculoService.ObterTodosAsync(concessionariaId);
            return Ok(veiculos);
        }

        [HttpGet("{concessionariaId}/count")]
        [Authorize]
        public async Task<IActionResult> ContarVeiculos(Guid concessionariaId)
        {
            var veiculos = await _veiculoService.ObterTodosAsync(concessionariaId);
            return Ok(new { count = veiculos.Count() });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var veiculo = await _veiculoService.ObterPorIdAsync(id);
            if (veiculo == null)
            {
                return NotFound();
            }

            var veiculoDto = _mapper.Map<VeiculoDto>(veiculo);
            return Ok(veiculoDto);
        }

        [HttpGet("concessionaria/{concessionariaId}")]
        public async Task<IActionResult> ObterPorConcessionaria(Guid concessionariaId)
        {
            var veiculos = await _veiculoService.ObterPorConcessionariaAsync(concessionariaId);
            return Ok(veiculos);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> Adicionar([FromBody] VeiculoDto veiculoDto)
        {
            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;
            if (string.IsNullOrEmpty(concessionariaId))
            {
                return Unauthorized("ConcessionariaId não encontrada no token.");
            }

            var veiculo = await _veiculoService.AdicionarAsync(veiculoDto, Guid.Parse(concessionariaId));
            if (veiculo == null)
            {
                return BadRequest("Não foi possível adicionar o veículo.");
            }

            return Ok(veiculo);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> Atualizar(Guid id, VeiculoDto veiculoDto)
        {
            var veiculo = await _veiculoService.ObterPorIdAsync(id);
            if (veiculo == null)
            {
                return NotFound();
            }

            var veiculoAtualizado = _mapper.Map(veiculoDto, veiculo);
            await _veiculoService.AtualizarAsync(id, veiculoAtualizado);
            return Ok(veiculoAtualizado);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,AdminInterno")]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var veiculo = await _veiculoService.ObterPorIdAsync(id);
            if (veiculo == null)
            {
                return NotFound();
            }

            await _veiculoService.ExcluirAsync(id);
            return NoContent();
        }

        [HttpGet]
        [Route("/Veiculo")]
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;
            System.Diagnostics.Debug.WriteLine($"[VeiculoController] Claims do usuário: {string.Join(", ", User.Claims.Select(c => c.Type + ":" + c.Value))}");
            System.Diagnostics.Debug.WriteLine($"[VeiculoController] Autenticado: {User.Identity?.IsAuthenticated}, ConcessionariaId: {concessionariaId}");
            if (string.IsNullOrEmpty(concessionariaId))
            {
                if (User.Identity != null && User.Identity.IsAuthenticated)
                {
                    System.Diagnostics.Debug.WriteLine("[VeiculoController] Usuário autenticado, mas claim ConcessionariaId ausente.");
                    return Forbid("Usuário autenticado, mas claim ConcessionariaId ausente.");
                }
                System.Diagnostics.Debug.WriteLine("[VeiculoController] Usuário não autenticado, redirecionando para login.");
                return RedirectToAction("LoginView", "Usuario");
            }
            var veiculos = await _veiculoService.ObterPorConcessionariaAsync(Guid.Parse(concessionariaId));
            return View("~/Views/Veiculo/Index.cshtml", veiculos);
        }

        [HttpGet]
        [Route("/Veiculo/Create")]
        public IActionResult Create()
        {
            return View("~/Views/Veiculo/Create.cshtml");
        }

        [HttpPost]
        [Route("/Veiculo/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] VeiculoDto veiculoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;

            if (string.IsNullOrEmpty(concessionariaId))
                return Unauthorized("ConcessionariaId não encontrada.");

            await _veiculoService.AdicionarAsync(veiculoDto, Guid.Parse(concessionariaId));
            return Ok();
        }


        [HttpGet]
        [Route("/Veiculo/Edit/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var veiculo = await _veiculoService.ObterPorIdAsync(id);
            var dto = _mapper.Map<VeiculoDto>(veiculo);
            return View("~/Views/Veiculo/Edit.cshtml", dto);
        }

        [HttpPost]
        [Route("/Veiculo/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [FromBody] VeiculoDto veiculoDto)
        {
            if (id != veiculoDto.VeiculoId)
                return BadRequest("O ID da rota não corresponde ao ID do veículo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var veiculo = _mapper.Map<Veiculo>(veiculoDto);
            await _veiculoService.AtualizarAsync(id, veiculo);
            return Ok();
        }

        [HttpGet]
        [Route("/Veiculo/Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var veiculo = await _veiculoService.ObterPorIdAsync(id);
            var dto = _mapper.Map<VeiculoDto>(veiculo);
            return View("~/Views/Veiculo/Delete.cshtml", dto);
        }

        [HttpPost]
        [Route("/Veiculo/Delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _veiculoService.ExcluirAsync(id);
            return Ok();
        }
    }
}