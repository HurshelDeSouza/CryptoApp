using CryptoApp.Models;
using CryptoApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System;
using System.Security.Cryptography;
using System.Text;

namespace CryptoApp.Controllers
{

    public class AccountController : Controller
    {
        private readonly TemplateService _templateService;
        private readonly CryptoDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache;
        private readonly AppSettings _appSettings;

        private readonly string secretKey = "TuClaveSecretaMuySegura"; // Mueve esto a appsettings.json para mayor seguridad

        public AccountController(CryptoDbContext context, IEmailService emailService, TemplateService templateService, IMemoryCache cache, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _emailService = emailService;
            _templateService = templateService;
            _cache = cache;
            _appSettings = appSettings.Value;
        }

        public IActionResult RegistrationConfirmation(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                email = TempData["CustomerEmail"]?.ToString();
                if (string.IsNullOrEmpty(email))
                {
                    return RedirectToAction("Register");
                }
            }

            ViewBag.Email = email;
            ViewBag.MailSoporte = _appSettings.MailSoporte;
            ViewBag.TelSoporte = _appSettings.TelSoporte;

            return View();
        }

        // Mostrar el formulario de registro
        [HttpGet]
        public IActionResult Register()
        {
            return View(new Customer());
        }

        // Manejar el envío del formulario de registro
        [HttpPost]
        public async Task<IActionResult> Register(Customer customer)
        {
            if (ModelState.IsValid)
            {
                // Verificar si el correo ya está registrado
                if (await _context.Customers.AnyAsync(c => c.Email == customer.Email))
                {
                    ModelState.AddModelError("Email", "Este correo ya está registrado.");
                    return View(customer);
                }

                // Verificar si el teléfono ya está registrado
                if (await _context.Customers.AnyAsync(c => c.Phone == customer.Phone))
                {
                    ModelState.AddModelError("Phone", "Este número de teléfono ya está registrado.");
                    return View(customer);
                }

                // Inicializar valores del cliente
                customer.AcceptPromoEmail = Request.Form["AcceptPromoEmail"] == "true";
                customer.EmailValidated = false;

                // Guardar el cliente en la base de datos
                try
                {
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error al guardar el registro: {ex.Message}");
                    return View(customer);
                }

                // Enviar correo de verificación
                await SendVerificationEmail(customer);

                TempData["CustomerEmail"] = customer.Email;
                return RedirectToAction("RegistrationConfirmation");
            }

            return View(customer);
        }

        // Manejar la verificación del correo
        public async Task<IActionResult> VerifyEmail(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("El token no es válido.");
            }

            // Cambiado a DecryptEmail
            var email = DecryptEmail(token);
            if (email == null)
            {
                return BadRequest("El token es inválido o ha expirado.");
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            if (customer == null)
            {
                return NotFound("Correo no encontrado.");
            }


            // Si el correo ya está validado
            if (customer.EmailValidated == true)
            {
                TempData["Message"] = "Su Email ya ha sido verificado. <br>" +
                    "Ahora puede ingresar al sistema.";
                return RedirectToAction("EmailAlreadyValidated");
            }

            customer.EmailValidated = true; // Marcar el correo como validado
            await _context.SaveChangesAsync();

            // Cambiado a EncryptEmail
            string encryptedEmail = EncryptEmail(email);
            return RedirectToAction("SetPassword", new { encryptedEmail });
        }

        [HttpGet]
        public IActionResult EmailAlreadyValidated()
        {
            if (TempData["Message"] == null)
            {
                return RedirectToAction("Login"); // Redirigir al login si no hay mensaje
            }

            ViewBag.Message = TempData["Message"]?.ToString();
            return View();
        }


        // Método para enviar el correo de verificación
        private async Task SendVerificationEmail(Customer customer)
        {
            // Cambiado a EncryptEmail
            string token = EncryptEmail(customer.Email);

            string verificationLink = Url.Action("VerifyEmail", "Account", new { token }, Request.Scheme);

            string body = $"Hola {customer.Nombre},<br><br>" +
                          $"Gracias por registrarte. Haz clic en el siguiente enlace para verificar tu correo:<br>" +
                          $"<a href='{verificationLink}'>Verificar mi correo</a><br><br>" +
                          $"Saludos,<br>Equipo de GHR I & T.";

            try
            {
                await _emailService.SendEmailAsync(customer.Email, "Verifica tu correo electrónico", body);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
            }
        }

        // Método para encriptar datos
        private string EncryptEmail(string email)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(secretKey.PadRight(32).Substring(0, 32)); // Llave de 32 bytes
                aes.IV = new byte[16]; // Vector de inicialización en cero

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                {
                    var plainText = Encoding.UTF8.GetBytes(email);
                    var cipherText = encryptor.TransformFinalBlock(plainText, 0, plainText.Length);
                    return Convert.ToBase64String(cipherText);
                }
            }
        }

        // Método para desencriptar datos
        private string DecryptEmail(string encryptedEmail)
        {
            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(secretKey.PadRight(32).Substring(0, 32)); // Llave de 32 bytes
                    aes.IV = new byte[16]; // Vector de inicialización en cero

                    using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                    {
                        var cipherText = Convert.FromBase64String(encryptedEmail);
                        var plainText = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                        return Encoding.UTF8.GetString(plainText);
                    }
                }
            }
            catch
            {
                return null; // Si falla, retorna null
            }
        }

        // Mostrar el formulario para establecer la contraseña
        [HttpGet]
        public async Task<IActionResult> SetPassword(string encryptedEmail)
        {
            if (string.IsNullOrEmpty(encryptedEmail))
            {
                return BadRequest("El token no es válido.");
            }

            var email = DecryptEmail(encryptedEmail);
            if (email == null)
            {
                return BadRequest("El token es inválido o ha expirado.");
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            if (customer == null)
            {
                return NotFound("Correo no encontrado.");
            }

            var model = new SetPasswordViewModel
            {
                Nombre = customer.Nombre,
                Email = customer.Email
            };

            return View(model);
        }

        // Manejar el envío del formulario de contraseña
        [HttpPost]
        public async Task<IActionResult> SetPassword(SetPasswordViewModel model)
        {

            if (ModelState.IsValid)
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == model.Email);
                if (customer == null)
                {
                    return NotFound("Correo no encontrado.");
                }

                if (model.Password != model.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Las contraseñas no coinciden.");
                    return View(model);
                }

                customer.PasswdLogin = BCrypt.Net.BCrypt.HashPassword(model.Password);
                await _context.SaveChangesAsync();

                TempData["Message"] = "¡Todo listo! Ya puedes comenzar a utilizar GHR I & T .";
                TempData["CustomerId"] = customer.IdCustomer; // Pasar CustomerId
                //return RedirectToAction("PasswordSuccess");
                string encryptedCustomerId = EncryptEmail(customer.IdCustomer.ToString());
                return RedirectToAction("SecurityQuestions", "Account", new { token = encryptedCustomerId });

            }

            return View(model);
        }

        // Mostrar el mensaje de éxito
        [HttpGet]
        public IActionResult PasswordSuccess()
        {
            if (TempData["Message"] == null)
            {
                return RedirectToAction("Index", "Home"); // Asegúrate de redirigir correctamente al login
            }

            ViewBag.Message = TempData["Message"]?.ToString();
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Validación del Modelo
            if (!ModelState.IsValid)
            {
                return View(model); // Retorna con errores de validación
            }

            //Búsqueda del Usuario
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == model.Email);

            if (customer == null)
            {
                ModelState.AddModelError("Email", "El correo ingresado no está registrado.");
                return View(model);
            }
            // Validación del Correo Electrónico
            if (customer.EmailValidated != true)
            {
                TempData["EmailValidationMessage"] = "Su cuenta ya ha sido creada, pero aún no ha validado su correo.";
                TempData["ResendEmailOption"] = true;
                TempData["CustomerEmail"] = customer.Email;
                return RedirectToAction("Login");
            }

            //Validación de Contraseña
            if (string.IsNullOrEmpty(customer.PasswdLogin) || !customer.PasswdLogin.StartsWith("$2"))
            {
                ModelState.AddModelError("Password", "Contraseña inválida.");
                return View(model);
            }

            // Verificar si las preguntas de seguridad están configuradas
            bool hasSecurityQuestions = await _context.CustomerQuestions
                .AnyAsync(q => q.IdCustomer == customer.IdCustomer);

            if (!hasSecurityQuestions)
            {
                // Redirigir al formulario de configuración de preguntas de seguridad
                string encryptedCustomerId = EncryptEmail(customer.IdCustomer.ToString());
                return RedirectToAction("SecurityQuestions", "Account", new { token = encryptedCustomerId });
            }


            // Manejo de intentos fallidos
            if (!BCrypt.Net.BCrypt.Verify(model.Password, customer.PasswdLogin))
            {
                customer.FailedLoginAttempts = (customer.FailedLoginAttempts ?? 0) + 1;

                if (customer.FailedLoginAttempts > 3) // Bloqueo de sesión después de 4 intentos fallidos
                {
                    customer.LockedUp = DateTime.UtcNow.AddSeconds(30); // Bloqueo por 2 minutos
                    TempData["BlockedUntil"] = customer.LockedUp.Value.ToString("yyyy-MM-ddTHH:mm:ssZ");
                    TempData["IsAccountBlocked"] = true; // Bloqueo de sesión
                    await _context.SaveChangesAsync();

                    ModelState.AddModelError("", "🚫 Tu cuenta ha sido bloqueada por demasiados intentos fallidos. Inténtalo de nuevo en 2 minutos.");
                    return View(model);
                }

                await _context.SaveChangesAsync();
                ModelState.AddModelError("Password", "La contraseña es incorrecta.");
                return View(model);
            }

            // Inicio de sesión exitoso
            customer.FailedLoginAttempts = 0;
            customer.LockedUp = null;
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, customer.IdCustomer.ToString()),
        new Claim(ClaimTypes.Name, customer.Nombre ?? "Usuario"),
        new Claim(ClaimTypes.Email, customer.Email)
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, // Mantiene la sesión aunque el navegador se cierre
                ExpiresUtc = DateTime.UtcNow.AddMinutes(30) // Expira en 30 minutos
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
            HttpContext.Session.SetString("UserId", customer.IdCustomer.ToString());
            HttpContext.Session.SetString("UserName", customer.Nombre ?? "Usuario");

            Console.WriteLine("CustomerId guardado en sesión: " + HttpContext.Session.GetString("UserId"));

            return RedirectToAction("Dashboard", "Crypto");

        }

        // Acción para reenviar el correo de confirmación
        [HttpPost]
        public async Task<IActionResult> ResendConfirmationEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["EmailResendError"] = "No se proporcionó un correo válido.";
                return RedirectToAction("Login");
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);

            if (customer == null)
            {
                TempData["EmailResendError"] = "El correo ingresado no está registrado.";
                return RedirectToAction("Login");
            }

            if (customer.EmailValidated == true)
            {
                TempData["EmailResendError"] = "El correo ya ha sido validado.";
                return RedirectToAction("Login");
            }

            // Reenviar el correo de verificación
            await SendVerificationEmail(customer);
            TempData["EmailResendSuccess"] = "El correo de confirmación ha sido reenviado.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            // Limpiar todas las variables de sesión
            HttpContext.Session.Clear();
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // Invalidar cookies de autenticación si las usas
            Response.Cookies.Delete(".AspNetCore.Session");

            return RedirectToAction("Login", "Account");
        }
        /* [HttpPost]
         public async Task<IActionResult> Logout()
         {
             await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
             return RedirectToAction("Login");
         }*/

        [HttpGet("Account/SecurityQuestions")]
        public async Task<IActionResult> SecurityQuestions(string token)
        {

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Account");
            }


            // Desencriptar el token para obtener el customerId
            string decryptedCustomerId = DecryptEmail(token);
            if (string.IsNullOrEmpty(decryptedCustomerId) || !int.TryParse(decryptedCustomerId, out int customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = HttpContext.Session.GetString("UserId");

            if (customerId <= 0)
            {
                return RedirectToAction("Login", "Account");
            }

            // Permitir acceso si no hay sesión pero el flujo es de registro
            if (string.IsNullOrEmpty(userId))
            {
                // Validar que el customerId es válido y no se trata de una reconfiguración
                bool hasSecurityQuestions = await _context.CustomerQuestions
                    .AnyAsync(q => q.IdCustomer == customerId);

                if (hasSecurityQuestions)
                {
                    return RedirectToAction("Dashboard", "Crypto");
                }

                // Continuar al flujo de preguntas de seguridad
            }
            else if (int.Parse(userId) != customerId)
            {
                return RedirectToAction("Login", "Account");
            }

            // Configurar encabezados para evitar almacenamiento en caché
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            // Obtener las preguntas de seguridad disponibles
            var availableQuestions = await _context.CustomerQrecoveries.ToListAsync();

            // Crear el modelo de la vista
            var model = new SecurityQuestionsViewModel
            {
                CustomerId = customerId,
                AvailableQuestions = availableQuestions,
                Token = token
            };

            return View(model); // Renderizar la vista de preguntas de seguridad
        }

        [HttpPost("Account/SecurityQuestions")]
        public async Task<IActionResult> SecurityQuestions(SecurityQuestionsViewModel model)
        {

            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, recarga las preguntas y devuelve la vista con errores
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View(model);
            }

            if (string.IsNullOrEmpty(Request.Form["Token"]))
            {
                ModelState.AddModelError("", "El token no es válido.");
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View(model);
            }

            string decryptedCustomerId = DecryptEmail(Request.Form["Token"]);
            if (string.IsNullOrEmpty(decryptedCustomerId) || !int.TryParse(decryptedCustomerId, out int customerId))
            {
                ModelState.AddModelError("", "El token es inválido o ha expirado.");
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View(model);
            }

            // Validar que el cliente no tenga ya preguntas configuradas
            bool hasSecurityQuestions = await _context.CustomerQuestions
                .AnyAsync(q => q.IdCustomer == customerId);

            if (hasSecurityQuestions)
            {
                // Si ya tiene preguntas configuradas, redirigir al Dashboard
                TempData["Message"] = "Ya tienes preguntas de seguridad configuradas.";
                return RedirectToAction("Dashboard", "Crypto");
            }

            model.CustomerId = customerId;


            if (model.CustomerId <= 0)
            {
                ModelState.AddModelError("", "ID de cliente inválido.");
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View(model);
            }

            // Verificar que todas las preguntas y respuestas estén llenas
            if (model.Q1 == null || model.Q2 == null || model.Q3 == null ||
                string.IsNullOrWhiteSpace(model.A1) || string.IsNullOrWhiteSpace(model.A2) || string.IsNullOrWhiteSpace(model.A3))
            {
                ModelState.AddModelError("", "Debe completar todas las preguntas y respuestas.");
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View(model);
            }

            // Verificar que el cliente exista
            var customer = await _context.Customers.FindAsync(model.CustomerId);
            if (customer == null)
            {
                ModelState.AddModelError("", "El cliente no existe.");
                return View(model);
            }

            // Verificar que las preguntas seleccionadas sean diferentes
            var selectedQuestions = new[] { model.Q1, model.Q2, model.Q3 };
            if (selectedQuestions.Distinct().Count() != 3)
            {
                ModelState.AddModelError("", "No puedes seleccionar la misma pregunta más de una vez.");
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View(model);
            }

            // Crear las preguntas y respuestas
            var customerQuestions = new List<CustomerQuestion>
    {
        new CustomerQuestion
        {
            IdCustomer = model.CustomerId,
            IdQuestion = model.Q1,
            Response = BCrypt.Net.BCrypt.HashPassword(model.A1),
            Order = 1
        },
        new CustomerQuestion
        {
            IdCustomer = model.CustomerId,
            IdQuestion = model.Q2,
            Response = BCrypt.Net.BCrypt.HashPassword(model.A2),
            Order = 2
        },
        new CustomerQuestion
        {
            IdCustomer = model.CustomerId,
            IdQuestion = model.Q3,
            Response = BCrypt.Net.BCrypt.HashPassword(model.A3),
            Order = 3
        }
    };

            // Guardar preguntas en la base de datos
            _context.CustomerQuestions.AddRange(customerQuestions);
            await _context.SaveChangesAsync();

            // Establecer sesión para el usuario (en caso de que aún no esté configurada)
            HttpContext.Session.SetString("UserId", model.CustomerId.ToString());

            TempData["Message"] = "Preguntas de seguridad configuradas con éxito.";
            return RedirectToAction("Dashboard", "Crypto");
        }

        // ================================================
        //  A) OBTENER PREGUNTAS DE SEGURIDAD (JSON)
        // ================================================
        [HttpGet]
        public async Task<IActionResult> GetSecurityQuestionsForPassword()
        {
            // 1. Verificar sesión
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int customerId))
            {
                // Usuario no autenticado o sesión expirada
                return Json(new { success = false, message = "Usuario no autenticado." });
            }

            // 2. Buscar las preguntas asociadas a este usuario
            var userQuestions = await _context.CustomerQuestions
                .Where(q => q.IdCustomer == customerId)
                .Include(q => q.IdQuestionNavigation) // Asegúrate de tener la relación de navegación
                .OrderBy(q => q.Order)               // si usas un campo "Order"
                .ToListAsync();

            if (!userQuestions.Any())
            {
                // Si no tiene preguntas
                return Json(new { success = false, message = "No tienes preguntas de seguridad configuradas." });
            }

            // 3. Preparar la respuesta JSON
            var questions = userQuestions.Select(q => new
            {
                questionId = q.IdQuestion,
                questionText = q.IdQuestionNavigation.Question // la columna "Question"
            }).ToList();

            return Json(new { success = true, questions });
        }

        // ================================================
        //  B) VERIFICAR RESPUESTAS DE SEGURIDAD
        // ================================================
        // DTO para recibir un array de { questionId, answer }
        public class VerifySecurityAnswersModel
        {
            public List<SecurityAnswerDTO> Answers { get; set; }
        }

        public class SecurityAnswerDTO
        {
            public int QuestionId { get; set; }
            public string Answer { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> VerifySecurityAnswersForPassword([FromBody] VerifySecurityAnswersModel model)
        {
            // 1. Verificar sesión
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int customerId))
            {
                return Json(new { success = false, message = "Usuario no autenticado o sesión expirada." });
            }

            // 2. Cargar las preguntas del usuario
            var userQuestions = await _context.CustomerQuestions
                .Where(q => q.IdCustomer == customerId)
                .ToListAsync();

            if (!userQuestions.Any())
            {
                return Json(new { success = false, message = "No hay preguntas de seguridad configuradas para tu cuenta." });
            }

            // 3. Verificar cada respuesta
            foreach (var answerDTO in model.Answers)
            {
                // Buscar la question en la BD
                var question = userQuestions.FirstOrDefault(q => q.IdQuestion == answerDTO.QuestionId);
                if (question == null)
                {
                    return Json(new { success = false, message = "Pregunta inválida." });
                }

                // Comparar la respuesta con la guardada (hash bcrypt)
                bool isMatch = BCrypt.Net.BCrypt.Verify(answerDTO.Answer ?? "", question.Response);
                if (!isMatch)
                {
                    // Respuesta incorrecta
                    // En lugar de reintentar, podemos directamente forzar "Contactar Soporte"
                    return Json(new
                    {
                        success = false,
                        message = "Las respuestas no coinciden. Contacte al soporte técnico: 53065305"
                    });
                }
            }

            // Si todas las respuestas son correctas
            return Json(new { success = true });
        }

        // ================================================
        //  C) Cambiar Contraseña (ya lo tienes)
        // ================================================
        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromForm] ChangePasswordViewModel model)
        {
            // Lógica normal de cambiar contraseña...
            // (Tu fetch actual envía "ChangePassword.CurrentPassword", etc.)
            // ...

            return Json(new { success = true });
        }


        [HttpPost]
        public async Task<IActionResult> VerifyPassword([FromBody] PasswordRequestModel model)
        {
            Console.WriteLine("Verificando sesión...");

            try
            {
                if (model == null || string.IsNullOrEmpty(model.Password))
                {
                    Console.WriteLine("Contraseña no proporcionada.");
                    return BadRequest(new { success = false, message = "Contraseña no proporcionada." });
                }

                var userId = HttpContext.Session.GetString("UserId");
                Console.WriteLine($"UserId en sesión: {userId}");

                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                {
                    Console.WriteLine("Sesión no encontrada o usuario no autenticado.");
                    return Unauthorized(new { success = false, message = "Usuario no autenticado." });
                }

                var customer = await _context.Customers.FindAsync(id);
                if (customer == null)
                {
                    Console.WriteLine($"Usuario con ID {id} no encontrado en la base de datos.");
                    return Unauthorized(new { success = false, message = "Usuario no encontrado." });
                }

                if (!BCrypt.Net.BCrypt.Verify(model.Password, customer.PasswdLogin))
                {
                    Console.WriteLine("Contraseña incorrecta.");
                    return Unauthorized(new { success = false, message = "Contraseña incorrecta." });
                }

                Console.WriteLine("Contraseña verificada correctamente.");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Ocurrió un error interno." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSecurityQuestions()
        {
            var userId = HttpContext.Session.GetString("UserId");
            Console.WriteLine($"🔍 Intentando obtener UserId desde sesión en UpdateSecurityQuestions: {userId}");

            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int customerId))
            {
                Console.WriteLine("❌ No se encontró UserId en sesión.");
                return Unauthorized(new { success = false, message = "Usuario no autenticado." });
            }

            Console.WriteLine($"✅ CustomerId recuperado en UpdateSecurityQuestions: {customerId}");

            // 🔹 Obtener solo las preguntas seleccionadas por el usuario
            var customerQuestions = await _context.CustomerQuestions
                .Where(q => q.IdCustomer == customerId)
                .OrderBy(q => q.Order)
                .Select(q => q.IdQuestion) // Solo el ID de la pregunta
                .ToListAsync();

            var availableQuestions = await _context.CustomerQrecoveries.ToListAsync();

            return Json(new
            {
                success = true,
                customerId = customerId,
                selectedQuestions = customerQuestions,
                availableQuestions
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSecurityQuestions(SecurityQuestionsViewModel model)
        {

            Console.WriteLine($"🔍 Preguntas Recibidas en el POST:");
            Console.WriteLine($"Q1: {model.Q1}");
            Console.WriteLine($"Q2: {model.Q2}");
            Console.WriteLine($"Q3: {model.Q3}");


            var userId = HttpContext.Session.GetString("UserId");


            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int customerId))
            {
                Console.WriteLine("❌ No se encontró UserId en sesión.");
                return RedirectToAction("Login", "Account");
            }


            if (model.CustomerId <= 0)
            {
                model.CustomerId = customerId;
            }

            // 📢 LOG para depuración: Verificar lo que recibe el servidor
            Console.WriteLine($"🔍 Preguntas Recibidas en el POST:");
            Console.WriteLine($"Q1: {model.Q1}");
            Console.WriteLine($"Q2: {model.Q2}");
            Console.WriteLine($"Q3: {model.Q3}");

            var selectedQuestions = new List<int> { model.Q1, model.Q2, model.Q3 };

            if (selectedQuestions.Distinct().Count() != 3)
            {
                Console.WriteLine("❌ Error: Se han enviado preguntas duplicadas al servidor.");
                ModelState.AddModelError("", "Debes seleccionar tres preguntas diferentes.");
                model.AvailableQuestions = await _context.CustomerQrecoveries.ToListAsync();
                return View("~/Views/Crypto/UserProfile.cshtml", new MultiTabViewModel { SecurityQuestions = model });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Console.WriteLine("🗑️ Eliminando preguntas antiguas...");
                var existingQuestions = await _context.CustomerQuestions
                    .Where(q => q.IdCustomer == model.CustomerId)
                    .ToListAsync();

                if (existingQuestions.Any())
                {
                    _context.CustomerQuestions.RemoveRange(existingQuestions);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"✅ {existingQuestions.Count} preguntas eliminadas.");
                }

                Console.WriteLine("📝 Guardando nuevas preguntas...");

                var newQuestions = new List<CustomerQuestion>{
                  new CustomerQuestion { IdCustomer = model.CustomerId, IdQuestion = model.Q1, Response = BCrypt.Net.BCrypt.HashPassword(model.A1), Order = 1 },
                  new CustomerQuestion { IdCustomer = model.CustomerId, IdQuestion = model.Q2, Response = BCrypt.Net.BCrypt.HashPassword(model.A2), Order = 2 },
                  new CustomerQuestion { IdCustomer = model.CustomerId, IdQuestion = model.Q3, Response = BCrypt.Net.BCrypt.HashPassword(model.A3), Order = 3 }
                  };

                _context.CustomerQuestions.AddRange(newQuestions);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                Console.WriteLine("✅ Preguntas de seguridad actualizadas correctamente.");
                TempData["Success"] = "Preguntas de seguridad actualizadas correctamente.";

                return RedirectToAction("Dashboard", "Crypto");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"❌ Error al actualizar preguntas: {ex.Message}");
                ModelState.AddModelError("", "Error al actualizar las preguntas.");
                return View("~/Views/Crypto/UserProfile.cshtml", new MultiTabViewModel { SecurityQuestions = model });
            }
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View(); // Muestra un mensaje indicando que se envió el correo
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordViewModel model)
        {
            if (string.IsNullOrEmpty(model.Email) || !model.Email.Contains("@"))
            {
                return Json(new { success = false, message = "Por favor, ingrese un correo electrónico válido." });
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == model.Email);
            if (customer == null)
            {
                return Json(new { success = false, message = "El correo ingresado no está registrado." });
            }

            // 🔐 Generar un token seguro
            string token = Guid.NewGuid().ToString();

            // 🕒 Guardar en caché usando el token como clave (NO el email)
            _cache.Set($"PasswordReset_{token}", model.Email, TimeSpan.FromMinutes(30));

            // 🔗 Crear el enlace de restablecimiento
            string resetLink = Url.Action("ResetPassword", "Account", new { token }, Request.Scheme);

            // 📧 Enviar el correo
            string body = $"Hola,<br><br>Hemos recibido una solicitud para restablecer tu contraseña.<br>" +
                          $"Haz clic en el siguiente enlace para crear una nueva contraseña:<br>" +
                          $"<a href='{resetLink}'>Restablecer mi contraseña</a><br><br>Este enlace expirará en 30 minutos.";

            await _emailService.SendEmailAsync(model.Email, "Restablecer contraseña", body);

            return Json(new { success = true, message = "Le llegará un mensaje a su correo con el link de recuperación de contraseña." });
        }

        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("El token no es válido.");
            }

            // 🔍 Buscar email asociado al token en caché
            if (!_cache.TryGetValue($"PasswordReset_{token}", out string? email) || string.IsNullOrEmpty(email))
            {
                return BadRequest("El token ha expirado o no es válido.");
            }

            var model = new ResetPasswordViewModel
            {
                Token = token,
                Email = email
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 🔍 Buscar el email en caché con el token recibido
            if (!_cache.TryGetValue($"PasswordReset_{model.Token}", out string? email) || string.IsNullOrEmpty(email))
            {
                return BadRequest("El token ha expirado o no es válido.");
            }

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            if (customer == null)
            {
                return NotFound("El usuario no existe.");
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Las contraseñas no coinciden.");
                return View(model);
            }

            // 🔐 Actualizar la contraseña
            customer.PasswdLogin = BCrypt.Net.BCrypt.HashPassword(model.Password);
            await _context.SaveChangesAsync();

            // 🚨 Eliminar el token de caché para evitar reutilización
            _cache.Remove($"PasswordReset_{model.Token}");

            TempData["Message"] = "¡Tu contraseña se ha restablecido con éxito!";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            var model = new MultiTabViewModel
            {
                ChangePassword = new ChangePasswordViewModel()
            };

            return View("~/Views/Crypto/UserProfile.cshtml", model);
        }

        public IActionResult UserProfile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var customer = _context.Customers.FirstOrDefault(c => c.IdCustomer == int.Parse(userId));
            if (customer == null)
            {
                return NotFound("No se encontró el usuario.");
            }

            var model = new MultiTabViewModel
            {
                UploadDocument = new UploadDocumentViewModel
                {
                    CustomerId = customer.IdCustomer // 🔹 Se asegura de que esté disponible en la vista
                }
            };

            return View("~/Views/Crypto/UserProfile.cshtml", model);
        }

        [HttpGet]
        public IActionResult GetCustomerId()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int customerId))
            {
                return Json(new { success = false, message = "Usuario no autenticado." });
            }

            return Json(new { success = true, customerId });
        }


        [HttpPost]
        public async Task<IActionResult> UploadDocument([Bind(Prefix = "UploadDocument")] UploadDocumentViewModel model)
        {
            Console.WriteLine("📤 Intentando subir documento...");

            // 1. Validar el modelo
            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState inválido.");
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"Campo: {error.Key}, Error: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                }
                return View("~/Views/Crypto/UserProfile.cshtml", new MultiTabViewModel { UploadDocument = model });
            }

            // 2. Mensajes en consola de depuración
            Console.WriteLine($"✅ CustomerId recibido: {model.CustomerId}");
            Console.WriteLine($"✅ Tipo de documento: {model.DocumentType}");
            Console.WriteLine($"✅ Imagen frontal recibida: {model.FrontImage?.FileName}");

            // 3. Verificar si el customer existe
            var customer = await _context.Customers.FindAsync(model.CustomerId);
            if (customer == null)
            {
                Console.WriteLine("❌ No se encontró el usuario.");
                ModelState.AddModelError("", "No se encontró el usuario.");
                return View("~/Views/Crypto/UserProfile.cshtml", new MultiTabViewModel { UploadDocument = model });
            }

            // 4. Buscar si ya existe un registro para este IdCustomer (sin filtrar por Type)
            var existingCustomerPic = await _context.CustomerPics
                .FirstOrDefaultAsync(cp => cp.IdCustomer == model.CustomerId);

            if (existingCustomerPic == null)
            {
                // 4A. No existe => INSERT
                var newCustomerPic = new CustomerPic
                {
                    // PK (idcustomer_pic) autoincrementado por la BD
                    IdCustomer = model.CustomerId,
                    // OJO: Si usas "type" solo para mostrar, lo asignas aquí:
                    Type = model.DocumentType,
                    PictureFront = await ConvertToBytes(model.FrontImage),
                    PictureBack = (model.DocumentType == "Pasaporte")
                                  ? null
                                  : await ConvertToBytes(model.BackImage)
                };

                _context.CustomerPics.Add(newCustomerPic);
                Console.WriteLine("✅ Documento guardado en la base de datos (INSERT).");
            }
            else
            {
                // 4B. Sí existe => UPDATE
                // Se actualiza el registro con los nuevos datos,
                // independientemente de si cambió Type o no
                existingCustomerPic.Type = model.DocumentType;
                existingCustomerPic.PictureFront = await ConvertToBytes(model.FrontImage);

                if (model.DocumentType == "Pasaporte")
                {
                    existingCustomerPic.PictureBack = null;
                }
                else
                {
                    existingCustomerPic.PictureBack = await ConvertToBytes(model.BackImage);
                }

                // EF Core rastrea automáticamente los cambios
                // _context.CustomerPics.Update(existingCustomerPic); // opcional
                Console.WriteLine("✅ Documento existente actualizado en la base de datos (UPDATE).");
            }

            // 5. Guardar cambios
            await _context.SaveChangesAsync();

            // 6. Mensaje de éxito y retornar vista
            TempData["Success"] = "Documento subido (o actualizado) correctamente.";
            return View("~/Views/Crypto/UserProfile.cshtml", new MultiTabViewModel
            {
                UploadDocument = new UploadDocumentViewModel()
            });
        }


        // Método para convertir imágenes a bytes
        private async Task<byte[]> ConvertToBytes(IFormFile file)
        {
            if (file == null) return null;
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }
    }
}