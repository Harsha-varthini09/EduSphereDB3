namespace EduSphereDB.Api.Models;
public partial class Course { public int Id {get;set;} public string Code {get;set;}=""; public string Title {get;set;}=""; public string? Description {get;set;} public int Credits {get;set;} public int TeacherId {get;set;} public DateTime CreatedAt {get;set;} }
