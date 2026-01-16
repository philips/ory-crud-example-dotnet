using Microsoft.Extensions.Configuration;
using Ory.Client.Api;
using Ory.Client.Client;
using Ory.Client.Model;
using System;
using System.Collections.Generic;

namespace OryExampleCli
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintUsage();
                return;
            }

            // Build configuration
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            string? oryUrl = config["Ory:Url"];
            string? oryApiKey = config["Ory:ApiKey"];

            if (string.IsNullOrEmpty(oryUrl) || string.IsNullOrEmpty(oryApiKey))
            {
                Console.WriteLine("Error: Ory:Url or Ory:ApiKey not found in appsettings.json");
                return;
            }

            // Configure Ory Client
            var configuration = new Configuration();
            configuration.BasePath = oryUrl;
            configuration.AccessToken = oryApiKey;

            var identityApi = new IdentityApi(configuration);

            string command = args[0].ToLower();

            try
            {
                switch (command)
                {
                    case "create":
                        if (args.Length < 3)
                        {
                            Console.WriteLine("Usage: create <username> <password>");
                            return;
                        }
                        CreateIdentity(identityApi, args[1], args[2]);
                        break;
                    case "update":
                        if (args.Length < 3)
                        {
                            Console.WriteLine("Usage: update <id> <json-patch>");
                            Console.WriteLine("Example: update <id> '[{\"op\": \"replace\", \"path\": \"/traits/email\", \"value\": \"new@email.com\"}]'");
                            return;
                        }
                        UpdateIdentity(identityApi, args[1], args[2]);
                        break;
                    case "delete":
                        if (args.Length < 2)
                        {
                            Console.WriteLine("Usage: delete <id>");
                            return;
                        }
                        DeleteIdentity(identityApi, args[1]);
                        break;
                    default:
                        Console.WriteLine($"Unknown command: {command}");
                        PrintUsage();
                        break;
                }
            }
            catch (ApiException e)
            {
                Console.WriteLine($"Error occurred: {e.Message}");
                Console.WriteLine($"Status Code: {e.ErrorCode}");
                Console.WriteLine($"Content: {e.ErrorContent}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"An error occurred: {e.Message}");
            }
        }

        static void PrintUsage()
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("  create <username> <password>");
            Console.WriteLine("  update <id> <json-patch>");
            Console.WriteLine("  delete <id>");
        }

        static void CreateIdentity(IdentityApi identityApi, string username, string password)
        {
            var identityBody = new ClientCreateIdentityBody(
                schemaId: "preset://email",
                traits: new { email = username },
                credentials: new ClientIdentityWithCredentials
                {
                    Password = new ClientIdentityWithCredentialsPassword
                    {
                        Config = new ClientIdentityWithCredentialsPasswordConfig(password: password)
                    }
                }
            );

            var identity = identityApi.CreateIdentity(identityBody);
            Console.WriteLine($"Successfully created identity with ID: {identity.Id}");
            Console.WriteLine($"Created identity for: {username}");
        }

        static void UpdateIdentity(IdentityApi identityApi, string id, string jsonPatch)
        {
            var patchDocument = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ClientJsonPatch>>(jsonPatch);
            if (patchDocument == null)
            {
                Console.WriteLine("Invalid JSON patch.");
                return;
            }

            var identity = identityApi.PatchIdentity(id, patchDocument);
            Console.WriteLine($"Successfully updated identity: {identity.Id}");
        }

        static void DeleteIdentity(IdentityApi identityApi, string id)
        {
            identityApi.DeleteIdentity(id);
            Console.WriteLine($"Successfully deleted identity: {id}");
        }
    }
}
