var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddServiceCollection(builder.Configuration);
var app = builder.Build();
//app.Services.AddCustomService(builder.Configuration);
app.UseSwagger();
app.UseSwaggerUI();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("CorsPolicy");
app.MapControllers();

app.Run();


