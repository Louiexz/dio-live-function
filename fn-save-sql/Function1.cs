using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using fn_save_sql.Model;

namespace AzureSQL.ToDo
{
    public class PostToDo
    {
        [Function("PostToDo")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "PostFunction")]
            HttpRequestData req,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("PostToDo");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            ToDoItem toDoItem =
                JsonConvert.DeserializeObject<ToDoItem>(requestBody);

            toDoItem.Id = Guid.NewGuid();

            toDoItem.url = "google.com?id=" + toDoItem.Id;

            toDoItem.completed ??= false;

            string connString =
                Environment.GetEnvironmentVariable("SqlConnectionString");

            await using var conn = new NpgsqlConnection(connString);

            await conn.OpenAsync();

            var cmd = new NpgsqlCommand(
                @"INSERT INTO todo (id, url, completed)
                  VALUES (@id, @url, @completed)",
                conn);

            cmd.Parameters.AddWithValue("id", toDoItem.Id);
            cmd.Parameters.AddWithValue("url", toDoItem.url);
            cmd.Parameters.AddWithValue("completed", toDoItem.completed);

            await cmd.ExecuteNonQueryAsync();

            var response = req.CreateResponse(HttpStatusCode.Created);

            await response.WriteStringAsync("ToDo criado");

            return response;
        }
    }
}