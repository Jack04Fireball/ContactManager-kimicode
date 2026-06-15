namespace ContactManager.Tests;

using System;
using System.Linq;
using ContactManager.Core.Helpers;
using ContactManager.Core.Models;
using ContactManager.Core.Services;
using Xunit;

/// <summary>
/// Unit-Tests für den ContactService.
/// </summary>
public class ContactServiceTests
{
    private static ContactService CreateService(out InMemoryDataStore store)
    {
        store = new InMemoryDataStore();
        return new ContactService(store);
    }

    [Fact]
    public void AddContact_Customer_IncreasesCustomerCount()
    {
        var service = CreateService(out _);
        service.AddContact(new Customer { FirstName = "Max", LastName = "Muster" });

        Assert.Single(service.GetAllCustomers());
    }

    [Fact]
    public void AddContact_Employee_AssignsEmployeeNumber()
    {
        var service = CreateService(out _);
        service.AddContact(new Employee { FirstName = "Anna", LastName = "Beispiel" });

        var employee = service.GetAllEmployees().First();
        Assert.True(employee.EmployeeNumber > 1000);
    }

    [Fact]
    public void AddContact_MissingFirstName_ThrowsValidationException()
    {
        var service = CreateService(out _);
        Assert.Throws<ValidationException>(() => service.AddContact(new Customer { LastName = "Muster" }));
    }

    [Fact]
    public void UpdateContact_ChangesNameAndTracksMutation()
    {
        var service = CreateService(out _);
        var customer = new Customer { FirstName = "Max", LastName = "Muster" };
        service.AddContact(customer);

        var updatedCustomer = new Customer
        {
            Id = customer.Id,
            FirstName = "Moritz",
            LastName = "Muster",
        };
        service.UpdateContact(updatedCustomer);

        var updated = service.GetAllCustomers().First();
        Assert.Equal("Moritz", updated.FirstName);
        Assert.Contains(updated.MutationHistory, m => m.FieldName == "Vorname");
    }

    [Fact]
    public void DeleteContact_RemovesContact()
    {
        var service = CreateService(out _);
        var customer = new Customer { FirstName = "Max", LastName = "Muster" };
        service.AddContact(customer);

        service.DeleteContact(customer.Id);

        Assert.Empty(service.GetAllContacts());
    }

    [Fact]
    public void SetContactStatus_ToPassive_UpdatesStatus()
    {
        var service = CreateService(out _);
        var customer = new Customer { FirstName = "Max", LastName = "Muster" };
        service.AddContact(customer);

        service.SetContactStatus(customer.Id, false);

        Assert.Equal(ContactStatus.Passive, service.GetAllCustomers().First().Status);
    }

    [Fact]
    public void Search_ByName_ReturnsMatchingContact()
    {
        var service = CreateService(out _);
        service.AddContact(new Customer { FirstName = "Max", LastName = "Muster" });
        service.AddContact(new Customer { FirstName = "Anna", LastName = "Muster" });

        var result = service.Search("Max", null, null);

        Assert.Single(result);
    }

    [Fact]
    public void AddNoteToCustomer_AddsNote()
    {
        var service = CreateService(out _);
        var customer = new Customer { FirstName = "Max", LastName = "Muster" };
        service.AddContact(customer);

        service.AddNoteToCustomer(customer.Id, "Testnotiz", "Autor");

        Assert.Single(service.GetAllCustomers().First().Notes);
    }

    [Fact]
    public void AddNoteToCustomer_EmptyContent_ThrowsValidationException()
    {
        var service = CreateService(out _);
        var customer = new Customer { FirstName = "Max", LastName = "Muster" };
        service.AddContact(customer);

        Assert.Throws<ValidationException>(() => service.AddNoteToCustomer(customer.Id, "", "Autor"));
    }

    [Fact]
    public void AddContact_Employee_InvalidManagementLevel_ThrowsValidationException()
    {
        var service = CreateService(out _);
        var employee = new Employee { FirstName = "Max", LastName = "Muster", ManagementLevel = 6 };
        Assert.Throws<ValidationException>(() => service.AddContact(employee));
    }
}
