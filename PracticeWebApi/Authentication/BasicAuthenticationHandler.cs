//using System.Net.Http.Headers;
//using System.Security.Claims;
//using System.Text;
//using System.Text.Encodings.Web;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.Extensions.Options;
//using Microsoft.Identity.Client;
//using PracticeWebApi.Interfaces.IServices;
//namespace PracticeWebApi.Authentication
//{
//    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
//    {
//        private readonly IEmployeeService _employeeService;
//        public BasicAuthenticationHandler
//            (
//               IOptionsMonitor<AuthenticationSchemeOptions> options,
//               ILoggerFactory logger,
//               UrlEncoder encoder,
//               ISystemClock clock,
//               IEmployeeService employeeService
//            ) : base(options, logger, encoder, clock)
//        {
//            _employeeService = employeeService;
//        }
//        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
//        {
//            if (!Request.Headers.ContainsKey("Authorization"))
//                return AuthenticateResult.Fail("Missing Authorization Header");
//            try
//            {
//                var authHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
//                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
//                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
//                var email = credentials[0];
//                var password = credentials[1];
//                var employee = await _employeeService.ValidateUserAsync(email, password);
//                if (employee == null)
//                    return AuthenticateResult.Fail("Invalid");

//                var claims = new[] { new Claim(ClaimTypes.Name,employee.Email),
//                new Claim(ClaimTypes.Role,"User")};
//                var identity = new ClaimsIdentity(claims, Scheme.Name);
//                var principal = new ClaimsPrincipal(identity);
//                var ticket = new AuthenticationTicket(principal, Scheme.Name);
//                return AuthenticateResult.Success(ticket);


//            }
//            catch
//            {
//                return AuthenticateResult.Fail("Invalid Authorization Header");
//            }
//        }
//    }
//}
