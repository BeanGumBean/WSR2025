
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using APIAUTHTRAIN4.Manager;
using DBLib;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

bool auth = false;

Error error = new Error
{
    Timestamp = 126381726,
    Message = "Не найдены комментарии для документа",
    ErrorCode = "2344"
};

APIAUTHTRAIN4.Manager.AuthorNorm authorNorm = new AuthorNorm { name = "Петр Петров", position = "Администратор" };

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var optionsBui = new DbContextOptionsBuilder<ContexnDB>();
optionsBui.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

ContexnDB? _context = new ContexnDB(optionsBui.Options);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters 
{ ValidateIssuerSigningKey = true, IssuerSigningKey = AuthOp.GetSymmetricSecurityKey()});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapPost("/api/v1/signin", (User logindata) =>
{
    Worker? worker = _context.Worker.FirstOrDefault(p => p.Email == logindata.name && p.Password == logindata.password);

    if (worker == null)
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    var jwt = new JwtSecurityToken(signingCredentials: new SigningCredentials(AuthOp.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));
    var encodejwt = new JwtSecurityTokenHandler().WriteToken(jwt);
    auth = true;
    return Results.Json(encodejwt);
});

app.MapGet("/api/v1/Documents", () =>
{
    if (auth == false)
        return Results.StatusCode(StatusCodes.Status401Unauthorized);

    var docs = _context.Documents.ToList();

    return Results.Json(docs);
});

app.MapGet("/api/v1/Document/{documentId:int}/Comments", (int documentId) =>
{
    if (auth == false)
        return Results.StatusCode(StatusCodes.Status401Unauthorized);

    DBLib.CommentOfDocument? comm = _context.CommentOfDocument.FirstOrDefault(p => p.Document_Id == documentId);
    if (comm == null)
        return Results.Json(error);

    var comms = _context.CommentOfDocument.Where(p => p.Document_Id == documentId).ToList();
    var normcomms = comms.Select(p => new APIAUTHTRAIN4.Manager.NormalComment
    {
        Id = p.Id,
        Document_Id = p.Document_Id,
        Date_Created = p.Date_Created,
        Date_Updated = p.Date_Updated,
        Author = authorNorm,
    });
    return Results.Json(normcomms);
});

app.MapPost("/api/v1/Document/{documentId:int}/Comment", async (int documentId, APIAUTHTRAIN4.Manager.NormalComment newnormcomm) =>
{
    if (auth == false)
        return Results.StatusCode(StatusCodes.Status401Unauthorized);

    DBLib.Documents? comm = _context.Documents.FirstOrDefault(p => p.Id == documentId);
    if (comm == null)
        return Results.StatusCode(StatusCodes.Status400BadRequest);

    DBLib.CommentOfDocument newcomm = new CommentOfDocument
    {
        Id = 0,
        Document_Id = documentId,
        Text = newnormcomm.Text,
        Date_Created = newnormcomm.Date_Created,
        Date_Updated = newnormcomm.Date_Updated,
        AuthortId = 1
    };
    _context.CommentOfDocument.Add(newcomm);
    await _context.SaveChangesAsync();
    return Results.StatusCode(StatusCodes.Status201Created);
});

app.Run();

public class AuthOp
{
    const string key = "MySuperSecretKey12341223412MySuperSecretKey12341223412MySuperSecretKey12341223412MySuperSecretKey12341223412";
    public static SymmetricSecurityKey GetSymmetricSecurityKey() => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
}

record class User(string name, string password);
