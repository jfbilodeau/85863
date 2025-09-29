using Microsoft.Identity.Client;

Console.WriteLine("Starting AuthOverlord...");

var clientId = Environment.GetEnvironmentVariable("AUTHOVERLORD_CLIENT_ID");
// Use for confidential client apps
//var clientSecret = Environment.GetEnvironmentVariable("AUTHOVERLORD_CLIENT_SECRET");
var tenantId = Environment.GetEnvironmentVariable("AUTHOVERLORD_TENANT_ID");

var publicClientApp = PublicClientApplicationBuilder
    .Create(clientId)
    .WithAuthority(AzureCloudInstance.AzurePublic, tenantId)
    // .WithTenantId(tenantId)
    .WithDefaultRedirectUri()
    .Build();

var scopes = new[]
{
    "User.Read",
    "https://graph.microsoft.com/ProfilePhoto.Read.All",
};

var authResult = await publicClientApp
    .AcquireTokenInteractive(scopes)
    .ExecuteAsync();

var account = authResult.Account;
var idToken = authResult.IdToken;
var accessToken = authResult.AccessToken;

Console.WriteLine($"Account: {account.Username}");

var claims = authResult.ClaimsPrincipal.Claims;

foreach (var claim in claims)
{
    Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");
}

var rnd = new Random();

// Console.WriteLine($"ID Token: {idToken[..^((int)rnd.NextInt64(10, 20))]}...");
// Console.WriteLine($"Access Token: {accessToken[..^((int)rnd.NextInt64(10, 20))]}...");

var profilePhotoUrl = "https://graph.microsoft.com/v1.0/me/photo/$value";
//https://graph.microsoft.com/v1.0/me/photos/648x648/$value

Console.WriteLine($"Getting profile photo from {profilePhotoUrl}...");

var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Authorization = new("Bearer", accessToken);

var response = await httpClient.GetAsync(profilePhotoUrl);

if (response.IsSuccessStatusCode)
{
    var contentType = response.Content.Headers.ContentType?.MediaType;
    var contentStream = await response.Content.ReadAsStreamAsync();

    var fileExtension = contentType switch
    {
        "image/jpeg" => "jpg",
        "image/png" => "png",
        _ => "bin"
    };

    var fileName = $"profile_photo_{account.Username.Replace("@", "_at_").Replace(".", "_")}.{fileExtension}";

    await using var fileStream = System.IO.File.Create(fileName);
    await contentStream.CopyToAsync(fileStream);

    Console.WriteLine($"Profile photo saved to {fileName}");
}
else
{
    Console.WriteLine($"Failed to get profile photo. Status code: {response.StatusCode}");
    var errorContent = await response.Content.ReadAsStringAsync();
    Console.WriteLine($"Error details: {errorContent}");
}

Console.WriteLine("Done!");