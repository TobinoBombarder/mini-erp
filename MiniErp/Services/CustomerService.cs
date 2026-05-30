using MiniErp.DTOs;
using MiniErp.Entities;
using MiniErp.Repositories.Interfaces;
using MiniErp.Services.Interfaces;

namespace MiniErp.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;

    public CustomerService(ICustomerRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CustomerResponseDto>> GetAllAsync()
    {
        var customers = await _repo.GetAllAsync();
        return customers.Select(MapToDto);
    }

    public async Task<CustomerResponseDto?> GetByIdAsync(int id)
    {
        var customer = await _repo.GetByIdAsync(id);
        return customer is null ? null : MapToDto(customer);
    }

    public async Task<CustomerResponseDto> CreateAsync(CustomerRequestDto dto)
    {
        if (await _repo.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException($"A customer with email '{dto.Email}' already exists.");

        var customer = new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            City = dto.City,
            PostalCode = dto.PostalCode
        };

        await _repo.AddAsync(customer);
        await _repo.SaveChangesAsync();
        return MapToDto(customer);
    }

    public async Task<CustomerResponseDto?> UpdateAsync(int id, CustomerRequestDto dto)
    {
        var customer = await _repo.GetByIdAsync(id);
        if (customer is null) return null;

        if (await _repo.EmailExistsAsync(dto.Email, excludeId: id))
            throw new InvalidOperationException($"A customer with email '{dto.Email}' already exists.");

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;
        customer.City = dto.City;
        customer.PostalCode = dto.PostalCode;

        await _repo.UpdateAsync(customer);
        await _repo.SaveChangesAsync();
        return MapToDto(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _repo.GetByIdAsync(id);
        if (customer is null) return false;

        await _repo.DeleteAsync(customer);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static CustomerResponseDto MapToDto(Customer c) => new()
    {
        Id = c.Id,
        FirstName = c.FirstName,
        LastName = c.LastName,
        Email = c.Email,
        Phone = c.Phone,
        Address = c.Address,
        City = c.City,
        PostalCode = c.PostalCode
    };
}
