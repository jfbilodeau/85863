using Microsoft.Azure.Cosmos;

Console.WriteLine("Starting Cosmos DB Demo...");

var connectionString = Environment.GetEnvironmentVariable("COSMOS_DB_CONNECTION_STRING");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("COSMOS_DB_CONNECTION_STRING environment variable is not set.");
    return;
}

var client = new CosmosClient(connectionString, new CosmosClientOptions
{
    SerializerOptions = new CosmosSerializationOptions
    {
        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
    }
});

var database = await client.CreateDatabaseIfNotExistsAsync("hr");

var result = await database.Database.CreateContainerIfNotExistsAsync("employees", "/id");

var container = result.Container;

var newEmployee = new Employee
{
    Id = "EN-1004",
    FirstName = "Grace",
    LastName = "Hopper",
    Dept = "IT",
    Salary = 750000,
    Office = "Ottawa"
};

await container.CreateItemAsync(newEmployee, new PartitionKey(newEmployee.Id));

var sql = "SELECT * FROM employees e";

var query = new QueryDefinition(sql);

using (var iterator = container.GetItemQueryIterator<Employee>(query))

while (iterator.HasMoreResults)
{
    var response = await iterator.ReadNextAsync();

    foreach (var employee in response)
    {
        Console.WriteLine($"ID: {employee.Id}, Name: {employee.FirstName} {employee.LastName}, Dept: {employee.Dept}, Salary: {employee.Salary}, Office: {employee.Office}");
    }
}

Console.WriteLine("Done!");