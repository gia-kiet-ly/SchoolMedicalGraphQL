using GraphQL.Client.Abstractions;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SchoolMedicalManagement.GraphQLClient.BlazorWAS.KietLG;
using SchoolMedicalManagement.GraphQLClient.BlazorWAS.KietLG.GraphQLClients;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IGraphQLClient>(c =>
    new GraphQLHttpClient(builder.Configuration["GraphQLURI"], new SystemTextJsonSerializer())
);

builder.Services.AddScoped<GraphQLConsumer>();
await builder.Build().RunAsync();
