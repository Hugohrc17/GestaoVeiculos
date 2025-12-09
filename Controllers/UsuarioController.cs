
using AutoMapper;
using GestãoCarros.Models;
using GestãoCarros.Models.Dtos;
using GestãoCarros.Models.Enums;
using GestãoCarros.Services.Usuarios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GestãoCarros.Controllers
{
    [Route("api/[controller]")]
    public class UsuarioController : Controller
    {
        private readonly UsuarioService _usuarioService;
        private readonly UserManager<Usuario> _userManager;
        private readonly IMapper _mapper;

        public UsuarioController(UsuarioService usuarioService, UserManager<Usuario> userManager, IMapper mapper)
        {
            _usuarioService = usuarioService;
            _userManager = userManager;
            _mapper = mapper;
        }

        [HttpGet("{concessionariaId}/count")]
        [Authorize]
        public async Task<IActionResult> ContarUsuarios(Guid concessionariaId)
        {
            var usuarios = await _usuarioService.ListarUsuariosInternosAsync(concessionariaId);
            return Ok(new { count = usuarios.Count() });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("mvc")]
        public async Task<IActionResult> Index()
        {
            var concessionariaId = User.FindFirst("ConcessionariaId")?.Value;
            var usuarios = await _usuarioService.ListarUsuariosInternosAsync(Guid.Parse(concessionariaId!));
            return View("~/Views/Usuario/Index.cshtml", usuarios);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("mvc/create")]
        public IActionResult Create()
        {
            var usuario = new Usuario
            {
                ConcessionariaId = Guid.Parse(User.FindFirst("ConcessionariaId")?.Value ?? Guid.Empty.ToString()),
                PerfilUsuario = PerfilUsuario.Interno
            };
            return View("~/Views/Usuario/Create.cshtml", usuario);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("mvc/create")]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            usuario.ConcessionariaId = Guid.Parse(User.FindFirst("ConcessionariaId")?.Value ?? Guid.Empty.ToString());
            usuario.PerfilUsuario = PerfilUsuario.Interno;
            var result = await _usuarioService.CriarUsuarioInternoMvcAsync(usuario);
            if (result.Succeeded)
                return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao cadastrar usuário interno.");
            return View("~/Views/Usuario/Create.cshtml", usuario);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("mvc/edit/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var usuario = await _usuarioService.ObterUsuarioPorIdAsync(id);
            if (usuario == null || usuario.PerfilUsuario != PerfilUsuario.Interno)
                return NotFound();
            return View("~/Views/Usuario/Edit.cshtml", usuario);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("mvc/edit")]
        public async Task<IActionResult> Edit(Usuario usuario)
        {
            var result = await _usuarioService.AtualizarUsuarioInternoAsync(usuario);
            if (result.Succeeded)
                return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao editar usuário interno.");
            return View("~/Views/Usuario/Edit.cshtml", usuario);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("mvc/delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var usuario = await _usuarioService.ObterUsuarioPorIdAsync(id);
            if (usuario == null || usuario.PerfilUsuario != PerfilUsuario.Interno)
                return NotFound();
            return View("~/Views/Usuario/Delete.cshtml", usuario);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("mvc/delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var result = await _usuarioService.ExcluirUsuarioInternoAsync(id);
            if (result.Succeeded)
                return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao excluir usuário interno.");
            var usuario = await _usuarioService.ObterUsuarioPorIdAsync(id);
            return View("~/Views/Usuario/Delete.cshtml", usuario);
        }

        [HttpPost("criar-usuario")]
        public async Task<IActionResult> CriarUsuario([FromBody] UsuarioDto usuarioDto, [FromQuery] string? role = null)
        {
            var result = await _usuarioService.CriarUsuarioAsync(usuarioDto, role!);
            if (result.Succeeded)
                return Ok("Usuário criado com sucesso.");
            return BadRequest(result.Errors);
        }

        [HttpPost("criar-usuario-interno")]
        public async Task<IActionResult> CriarUsuarioInterno([FromBody] UsuarioDto usuarioDto, [FromQuery] string? role = null)
        {
            var result = await _usuarioService.CriarUsuarioInternoAsync(usuarioDto, role!);
            if (result.Succeeded)
                return Ok("Usuário criado com sucesso.");
            return BadRequest(result.Errors);
        }

        [HttpPost("criar-role")]
        public async Task<IActionResult> CriarRole([FromQuery] string roleName)
        {
            var result = await _usuarioService.CriarRoleAsync(roleName);
            if (result.Succeeded)
                return Ok($"Role '{roleName}' criada com sucesso.");
            return BadRequest(result.Errors);
        }

        [HttpPost("adicionar-role")]
        public async Task<IActionResult> AdicionarUsuarioRole([FromQuery] string userId, [FromQuery] string roleName)
        {
            var result = await _usuarioService.AdicionarUsuarioRoleAsync(userId, roleName);
            if (result.Succeeded)
                return Ok($"Usuário adicionado à role '{roleName}' com sucesso.");
            return BadRequest(result.Errors);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioDto usuarioDto)
        {
            var usuario = await _usuarioService.AutenticarUsuarioAsync(usuarioDto.Email!, usuarioDto.Senha!);
            if (usuario == null)
                return Unauthorized("Usuário ou senha inválidos.");

            var roles = await _userManager.GetRolesAsync(usuario);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email ?? ""),
                new Claim("ConcessionariaId", usuario.ConcessionariaId.ToString())
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKey@2025SuperSecretKey@2025!#A1b2C3d4E5f6G7h8"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var cookieClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Email ?? ""),
                new Claim("ConcessionariaId", usuario.ConcessionariaId.ToString())
            };

            foreach (var role in roles)
                cookieClaims.Add(new Claim(ClaimTypes.Role, role));

            var claimsIdentity = new ClaimsIdentity(cookieClaims, IdentityConstants.ApplicationScheme);

            await HttpContext.SignInAsync(
                IdentityConstants.ApplicationScheme,
                new ClaimsPrincipal(claimsIdentity)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                usuarioId = usuario.Id,
                email = usuario.Email,
                concessionariaId = usuario.ConcessionariaId,
                roles = roles
            });
        }

        [HttpGet("/Usuario/Login")]
        [AllowAnonymous]
        public IActionResult LoginView()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Dashboard", "Home");

            return View("~/Views/Usuario/Login.cshtml");
        }

        [HttpPost("/Usuario/Login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginView(UsuarioDto usuarioDto)
        {
            var usuario = await _usuarioService.AutenticarUsuarioAsync(usuarioDto.Email!, usuarioDto.Senha!);

            if (usuario == null)
            {
                ModelState.AddModelError("", "Usuário ou senha inválidos.");
                return View("~/Views/Usuario/Login.cshtml", usuarioDto);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Email ?? ""),
                new Claim("ConcessionariaId", usuario.ConcessionariaId.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);

            await HttpContext.SignInAsync(
                IdentityConstants.ApplicationScheme,
                new ClaimsPrincipal(claimsIdentity)
            );

            return RedirectToAction("Dashboard", "Home");
        }

        [HttpGet("/Usuario/LoginToken")]
        [AllowAnonymous]
        public IActionResult LoginToken()
        {
            return View("~/Views/Usuario/LoginToken.cshtml");
        }

        [HttpGet("/Usuario/TesteToken")]
        public IActionResult TesteToken()
        {
            return Content("Token JWT válido! Usuário autenticado.");
        }
    }
}
