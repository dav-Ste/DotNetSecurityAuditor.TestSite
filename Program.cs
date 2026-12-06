using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace DotNetAISecurityAuditor.TestSite
{
    public class Program
    {
        public static Task Main(string[] args)
        {
            var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";

            return Microsoft.AspNetCore.WebHost.CreateDefaultBuilder(args)
                .UseUrls($"http://0.0.0.0:{port}")
                .Configure(app =>
                {
                    app.Run(async context =>
                    {
                        context.Response.ContentType = "text/plain";
                        await context.Response.WriteAsync("DotNetSecurityAuditor .NET 5 test site");
                    });
                })
                .Build()
                .RunAsync();
        }
    }
}
