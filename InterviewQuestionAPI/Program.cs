using InterviewQuestionAPI.DTOs;
using InterviewQuestionAPI.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.Sqlite;
using System.Collections;
using System.Text.Json.Serialization;
var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var queuemanagementApi = app.MapGroup("api/queuemanagements");
#region Create Database and Table if not exists
//app.MapGet("/CreateQueueManagement", () =>
//{

//    string dbPath = Path.Combine(AppContext.BaseDirectory, "DbFilesData\\DBQueueManagementSystem.db");
//    string dbPathsqlScript = Path.Combine(AppContext.BaseDirectory, "DbFilesData\\DBQueueManagementSystem.sql");

//    string sqlScript = File.ReadAllText(dbPathsqlScript); // โหลดไฟล์ SQL

//    // เชื่อมต่อและสร้างไฟล์ฐานข้อมูล
//    using (var connection = new SqliteConnection($"Data Source={dbPath}"))
//    {
//        connection.Open();

//        // รันคำสั่ง SQL
//        using (var command = connection.CreateCommand())
//        {
//            command.CommandText = sqlScript;
//            command.ExecuteNonQuery();
//        }
//    }

//}).WithName("CreateQueueManagement");
#endregion

//QueueManagements[] queueManagement = InterviewQuestionDbContext.ExecuteReaderQueueManagement(1).Select(q => new QueueManagements(q)).ToArray();
////var queuemanagementApi = app.MapGroup("/queuemanagements");
//queuemanagementApi.MapGet("/", () => queueManagement).WithName("GetQueueManagements");

//queuemanagementApi.MapGet("/{QueueID}", Results<Ok<QueueManagements>, NotFound> (int QueueID) =>
//    queueManagement.FirstOrDefault(a => a.QueueManagement.QueueID == QueueID) is { } queue
//        ? TypedResults.Ok(queue)
//        : TypedResults.NotFound())
//    .WithName("GetQueueManagementById");
queuemanagementApi.MapGet("", () =>
{
    QueueManagements[] queueManagement = InterviewQuestionDbContext.ExecuteReaderQueueManagement(0).Select(q => new QueueManagements(q)).ToArray();
    Results<Ok<QueueManagements>, NotFound<string>> queueItems = queueManagement.FirstOrDefault() is { } QueueManagement ? TypedResults.Ok(QueueManagement) : TypedResults.NotFound($"Queue not found.");
    return queueItems;
}).WithName("GetQueueManagements");
queuemanagementApi.MapGet("/{QueueID:int}", async (int QueueID) =>
{
    QueueManagements[] queueManagement = InterviewQuestionDbContext.ExecuteReaderQueueManagement(QueueID).Select(q => new QueueManagements(q)).ToArray();
    Results<Ok< QueueManagements >, NotFound<string>> queueItems = queueManagement.FirstOrDefault(a => a.QueueManagement.QueueID == QueueID) is { } QueueManagement ? TypedResults.Ok(QueueManagement) : TypedResults.NotFound($"Queue with ID {QueueID} not found.");
      return queueItems;
}).WithName("GetQueueManagementById");

app.Run();
public record QueueManagements(QueueManagement QueueManagement);

[JsonSerializable(typeof(QueueManagements[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
