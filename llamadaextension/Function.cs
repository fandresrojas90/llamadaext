using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace llamadaextension;

public class Function
{
    private static readonly HttpClient client = new();
    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="input">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
    public async Task<string> FunctionHandler(APIGatewayProxyRequest dto, ILambdaContext context)
    {
        Dto input = JsonConvert.DeserializeObject<Dto>(dto.Body);
        var uri = $"http://200.7.100.232:8088/ari/channels?" +
                 $"endpoint=iax2/inter/{input.inter}&extension={input.extension}" +
                 $"&context=laboratorio&priority=1&callerId=9001";
        var request = new HttpRequestMessage(HttpMethod.Post, uri);
        var byteArray = Encoding.ASCII.GetBytes($"pruebaapi:Dda80U6D2D");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

        var response = await client.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        return $"Status: {response.StatusCode}\nResponse: {responseBody}";
    }
}
