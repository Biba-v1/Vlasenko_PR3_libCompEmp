using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository) 
    {
        if (repository != null) 
            _repo = repository;
        else throw new ArgumentNullException("repo cannot be null",nameof(repository));

        _repo.FactoryRegistration(this);
    }
    public Company CreateCompany(string companyName)
    {
        int id;
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        if (_repo.Context.Companies.Count == 0) id = 1;
        else id = _repo.Context.Companies.Max(c => c.Id) + 1;   

        Company company = new Company(companyName, id);
        _repo.Context.Companies.Add(company);

        return company;
    }
    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));

        var company = _repo.GetCompany(companyId);
        if (company == null) return null;
        int id;

        if (company.Employees.Count == 0) id = 1;
        else id = company.Employees.Max(c => c.Id) + 1;

        Employee employee = new Employee(employeeName, id, companyId);

        company.Employees.Add(employee);
        return employee;
    }
    public Employee? CreateEmployee(string employeeName, Company company)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
        if (company == null) return null;

        int id;

        if (company.Employees.Count == 0) id = 1;
        else id = company.Employees.Max(c => c.Id) + 1;

        Employee employee = new Employee(employeeName, id, company);

        company.Employees.Add(employee);
        return employee;
    }
    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _repo.FactoryRegistration(null);
        GC.SuppressFinalize(this);
    }
}

