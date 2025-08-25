// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using AutoInject;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DotnetDay
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder webApplicationBuilder =
                WebApplication.CreateBuilder(args);

            webApplicationBuilder.Services.AddRazorPages(options =>
            {
                options.RootDirectory = "/Views/Pages";
            });

            webApplicationBuilder.Services.AddServerSideBlazor();
            webApplicationBuilder.Services.UseAutoInjection();

            WebApplication webApplication =
                webApplicationBuilder.Build();

            if (webApplication.Environment.IsDevelopment() is false)
            {
                webApplication.UseExceptionHandler("/Error");
                webApplication.UseHsts();
            }

            webApplication.UseHttpsRedirection();
            webApplication.UseStaticFiles();
            webApplication.UseRouting();
            webApplication.MapBlazorHub();
            webApplication.MapFallbackToPage("/_Host");
            webApplication.Run();
        }
    }
}
