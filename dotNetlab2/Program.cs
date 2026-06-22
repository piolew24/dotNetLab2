using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using dotNetlab2.Data;
using dotNetlab2.Models;

namespace dotNetlab2;

public class ApiTest
{
    public async Task GetCompanyDataAsync(string countryCode, string vatNumber)
    {
        using var db = new ViesDbContext();
        
        db.Database.EnsureCreated(); 
        
        var existingCompany = await db.Companies
            .Include(c => c.Country) 
            .FirstOrDefaultAsync(c => c.Country!.Code == countryCode && c.OrginalVatNumber == vatNumber);

        if (existingCompany != null)
        {
            Console.WriteLine("--- DANE POBRANE Z LOKALNEJ BAZY DANYCH ---");
            Console.WriteLine(existingCompany.ToString());
            return;
        }
        
        Console.WriteLine("--- BRAK W BAZIE. POBIERAM Z API... ---");
        using var client = new HttpClient();
        string call = "https://ec.europa.eu/taxation_customs/vies/rest-api/check-vat-number";

        var requestBody = new { countryCode = countryCode, vatNumber = vatNumber };
        string json = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await client.PostAsync(call, content);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Błąd API: {response.StatusCode}");
            return;
        }

        string responseBody = await response.Content.ReadAsStringAsync();
        ViesCompany? newCompany = JsonSerializer.Deserialize<ViesCompany>(responseBody);

        if (newCompany != null && newCompany.IsValid)
        {
            var country = await db.Countries.FirstOrDefaultAsync(c => c.Code == countryCode);
            if (country == null)
            {
                country = new Country { Code = countryCode };
                db.Countries.Add(country);
            }
            
            newCompany.Country = country;
            db.Companies.Add(newCompany);
            
            await db.SaveChangesAsync();
            
            Console.WriteLine("--- DANE ZAPISANE DO BAZY ---");
            Console.WriteLine(newCompany.ToString());
        }
        else
        {
            Console.WriteLine("Zwrócono nieprawidłowy numer VAT lub brak danych.");
        }
    }
}

class Program
{
    static async Task Main(string[] args)
    {
        ApiTest api = new ApiTest();
        
        await api.GetCompanyDataAsync("PL", "8960005851");
        
        Console.WriteLine("\nCzekam chwilę...\n");
        await Task.Delay(2000);
        
        await api.GetCompanyDataAsync("PL", "8960005851");
    }
}