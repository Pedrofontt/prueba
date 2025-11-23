using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prueba.Data;
using prueba.Models;
using prueba.Models.Account;
using System.Threading.Tasks;

namespace prueba.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;


        // CONSTRUCTOR DONDE SE INYECTAN LOS SERVICIOS DE IDENTITY
        public AccountController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Productos");
            }

            ModelState.AddModelError("", "Credenciales incorrectas.");
            return View(model);
        }

        // GET: /Account/Logout
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // GET: /Account/RegisterUser
        [HttpGet]
        public IActionResult RegisterUser()
        {
            return View();
        }

        // POST: /Account/RegisterUser
        [HttpPost]
        public async Task<IActionResult> RegisterUser(RegisterUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.Phone
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Asignar Rol "Cliente"
                await _userManager.AddToRoleAsync(user, "Cliente");

                // Crear registro en tabla Clientes
                var cliente = new Cliente
                {
                    NombreCompleto = model.FullName,   // ← Corrección importante
                    Telefono = model.Phone,
                    Email = model.Email,
                    Direccion = model.Direccion,
                    FechaRegistro = DateTime.Now
                };

                _context.Clientes.Add(cliente);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    throw;  // para que veas el error real
                }
                // Login automático
                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", "Productos");
            }

            // Manejar errores de Identity
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }
        // GET: /Account/RegisterAdmin
        [HttpGet]
        public IActionResult RegisterAdmin()
        {
            return View();
        }

        // POST: /Account/RegisterAdmin
        [HttpPost]
        public async Task<IActionResult> RegisterAdmin(RegisterAdminViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Código de administrador "duro" (para proyecto académico)
            const string adminCode = "ADMIN2025";

            if (model.AdminCode != adminCode)
            {
                ModelState.AddModelError("AdminCode", "Código de administrador incorrecto.");
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Asignar rol Admin
                await _userManager.AddToRoleAsync(user, "Admin");

                // (Opcional) Si quieres guardar admins también en Clientes, podrías hacerlo aquí.
                // En este ejemplo, NO se crea registro en Clientes.

                // Login automático
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Redirigir a página futura de Admin (luego creamos AdminController)
                return RedirectToAction("Index", "Admin");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }





    }
}
