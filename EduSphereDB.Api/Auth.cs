using EduSphereDB.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using System.Net;
using System.Net.Mail;
namespace EduSphereDB.Api;
public record Registration(string Name,DateOnly DateOfBirth,string Designation,string Email,string Password);
public record LoginInput(string Email,string Password);
public record RecoveryInput(string Email);
public record ResetInput(string Email,string Otp,string Password);
public class Recovery {private record Entry(string Code,DateTime Expiry,int Attempts);private readonly Dictionary<string,Entry> entries=new();public string? Issue(string email){lock(entries){if(entries.TryGetValue(email,out var e)&&e.Expiry>DateTime.UtcNow&&e.Expiry>DateTime.UtcNow.AddMinutes(9))return null;var code=RandomNumberGenerator.GetInt32(100000,1000000).ToString();entries[email]=new(code,DateTime.UtcNow.AddMinutes(10),0);return code;}}public bool Consume(string email,string code,Func<bool>? accept=null){lock(entries){if(!entries.TryGetValue(email,out var e)||e.Expiry<DateTime.UtcNow||e.Attempts>=5)return false;if(e.Code!=code){entries[email]=e with{Attempts=e.Attempts+1};return false;}if(accept!=null&&!accept())return false;entries.Remove(email);return true;}}}
[ApiController,Route("api/auth")]
public class AuthController(AppDb db,IPasswordHasher<Account> hasher,IConfiguration config,Recovery recovery,ILogger<AuthController> logger):ControllerBase{
static string Normalize(string s)=>s.Trim().ToLowerInvariant();static bool ValidPassword(string? s)=>s is {Length: >=8 and <=128};
[HttpPost("register")]public async Task<IActionResult> Register(Registration r){if(string.IsNullOrWhiteSpace(r.Name)||r.Name.Trim().Length>100||!MailAddress.TryCreate(r.Email,out _)||r.Email.Length>254||!ValidPassword(r.Password)||r.Designation is not ("Teacher" or "Student")||r.DateOfBirth>DateOnly.FromDateTime(DateTime.Today)||r.DateOfBirth<DateOnly.FromDateTime(DateTime.Today.AddYears(-120)))return BadRequest(new{message="Invalid registration details"});var email=Normalize(r.Email);if(await db.Accounts.AnyAsync(x=>x.Email==email))return Conflict(new{message="Email already registered"});var a=new Account{Name=r.Name.Trim(),Email=email,Designation=r.Designation,DateOfBirth=r.DateOfBirth};a.PasswordHash=hasher.HashPassword(a,r.Password);db.Accounts.Add(a);await db.SaveChangesAsync();return StatusCode(201,new{message="Registration successful"});}
[HttpPost("login")]public async Task<IActionResult> Login(LoginInput r){var a=await db.Accounts.SingleOrDefaultAsync(x=>x.Email==Normalize(r.Email));if(a==null||hasher.VerifyHashedPassword(a,a.PasswordHash,r.Password)==PasswordVerificationResult.Failed)return Unauthorized(new{message="Invalid credentials"});var token=new JwtSecurityToken("EduSphereDB","EduSphereDB",new[]{new Claim(ClaimTypes.NameIdentifier,a.Id.ToString()),new Claim(ClaimTypes.Name,a.Name),new Claim(ClaimTypes.Role,a.Designation)},expires:DateTime.UtcNow.AddHours(1),signingCredentials:new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),SecurityAlgorithms.HmacSha256));return Ok(new{token=new JwtSecurityTokenHandler().WriteToken(token),user=new{a.Id,a.Name,a.Email,a.Designation,a.DateOfBirth}});}
[HttpPost("forgot-password")]public async Task<IActionResult> Forgot(RecoveryInput r){var email=Normalize(r.Email);if(await db.Accounts.AnyAsync(x=>x.Email==email)){var code=recovery.Issue(email);if(code!=null){try{using var smtp=new SmtpClient(config["Smtp:Host"]??"smtp.gmail.com",config.GetValue<int>("Smtp:Port",587)){EnableSsl=true,Credentials=new NetworkCredential(config["Smtp:Username"],config["Smtp:Password"])};using var mail=new MailMessage(config["Smtp:From"]??config["Smtp:Username"]!,email,"EduSphereDB password recovery","Your one-time code: "+code+". Expires in 10 minutes.");await smtp.SendMailAsync(mail);}catch(Exception ex){logger.LogWarning("SMTP delivery failed: {Type}",ex.GetType().Name);}}}return Ok(new{message="If the account exists, a recovery code will be sent."});}
[HttpPost("reset-password")]public async Task<IActionResult> Reset(ResetInput r){
var email=Normalize(r.Email);
if(!ValidPassword(r.Password))return BadRequest(new{message="Password must contain 8 to 128 characters"});
var a=await db.Accounts.SingleOrDefaultAsync(x=>x.Email==email);
bool same=false;
if(a==null||!recovery.Consume(email,r.Otp,()=>{same=hasher.VerifyHashedPassword(a,a.PasswordHash,r.Password)!=PasswordVerificationResult.Failed;return !same;}))
return BadRequest(new{message=same?"Your new password cannot be the same as your current password. Please choose a different password.":"Invalid or expired code"});
a.PasswordHash=hasher.HashPassword(a,r.Password);await db.SaveChangesAsync();return Ok(new{message="Password updated"});}}
