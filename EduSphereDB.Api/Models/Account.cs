namespace EduSphereDB.Api.Models;
public partial class Account { public int Id {get;set;} public string Name {get;set;}=""; public DateOnly DateOfBirth {get;set;} public string Designation {get;set;}=""; public string Email {get;set;}=""; public string PasswordHash {get;set;}=""; }
