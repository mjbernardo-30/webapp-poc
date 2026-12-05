using WebApp.Poc.Regional;
using WebApp.Poc.SG;

var builder = WebApplication.CreateBuilder(args);

// Everything regional: Order (Index, Details), Customer, shared backends.
builder.Services.AddRegional().AddSgOverrides();

// SG-only services.
//builder.Services.AddScoped<ISgOrderAmendService, SgOrderAmendService>();

// To change a regional behaviour for SG, register a replacement here, e.g.
// builder.Services.AddSingleton<IOrderApi, SgOrderApi>();

var app = builder.Build();
app.UseRegionalPipeline();
app.Run();