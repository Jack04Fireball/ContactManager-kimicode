namespace ContactManager.Tests;

using System.IO;
using ContactManager.Core.Services;
using Xunit;

/// <summary>
/// Unit-Tests für den CSV-Import.
/// </summary>
public class CsvImportServiceTests
{
    [Fact]
    public void Import_ValidCustomerAndEmployee_ImportsBoth()
    {
        var service = new ContactService(new InMemoryDataStore());
        string path = Path.GetTempFileName() + ".csv";

        try
        {
            File.WriteAllText(path, "Type,FirstName,LastName,Email\nCustomer,Max,Muster,max@example.com\nEmployee,Anna,Beispiel,anna@example.com\n");
            int count = CsvImportService.Import(path, service);

            Assert.Equal(2, count);
            Assert.Single(service.GetAllCustomers());
            Assert.Single(service.GetAllEmployees());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
