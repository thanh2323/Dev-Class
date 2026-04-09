using DevClass.Application.Features.Participants.Commands.ApproveJoinRequest;
using DevClass.Application.Features.Participants.Commands.BanParticipant;
using DevClass.Application.Features.Participants.Commands.KickParticipant;
using DevClass.Application.Features.Participants.Commands.RejectJoinRequest;
using DevClass.Application.Features.Participants.Commands.RequestJoinRoom;
using DevClass.Application.Features.Participants.Commands.UnbanParticipant;
using DevClass.Application.Features.Participants.Queries.GetParticipants;
using DevClass.Application.Features.Rooms.Commands.CreateRoom;
using DevClass.Infrastructure;
using MediatR;
using Microsoft.OpenApi.Models;

var app = Program.BuildApp(args);
app.Run();

public partial class Program
{
    public static WebApplication BuildApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddInfrastructure(builder.Configuration);
        
        builder.Services.AddControllers();
        builder.Services.AddHealthChecks();
        
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateRoomCommand>());

        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "DevClass API",
                    Version = "v1"
                });
            });
        }

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "DevClass API v1");
            });
        }

        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}