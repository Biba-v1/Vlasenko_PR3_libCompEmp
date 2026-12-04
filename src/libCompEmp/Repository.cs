using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }
    public Repository(ApplicationContext context) 
    {
        if (context != null)
            Context = context;
        else throw new ArgumentNullException("repo cannot be null", nameof(context));
    }
    public void FactoryRegistration(CEFactory? factory)
    {
        _factory = factory;
    }

    public Company? AddCompany(string companyName) 
    {
        if (_factory == null) return null;
        else return _factory.CreateCompany(companyName);
    }
    public int AddCompanies(List<Company> companieslist) 
    {
        if (companieslist == null) throw new ArgumentNullException("Companies names is cannot be null", nameof(companieslist));
        Context.Companies.Clear();
        foreach (Company company in companieslist)
        {  
            Context.Companies.Add(company);
        }
        return Context.Companies.Count;
    }
    public Company? UpdateCompany(Company company) 
    {
        if (company == null) throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(company.Name)) throw new ArgumentException("Name cannot be null or empty.", nameof(company.Name));

        Company ncompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (ncompany == null) return null;

        ncompany.Name = company.Name;
        return ncompany;
    }
    public void RemoveCompany(Company company) 
    {
        if (company is null)
            return;
        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }
        company.Employees.Clear();
        Context.Companies.Remove(company);
    }
    public IEnumerable<Company> GetCompanies() 
    {
        List<Company> CopyCompanies = new List<Company>();

        foreach (var company in Context.Companies) 
            CopyCompanies.Add(company);

        return CopyCompanies;
    }
    public Company? GetCompany(int id) 
    {
        if (id <= 0) return null;

        foreach (var company in Context.Companies)
        {
            if (company.Id ==  id) return company;
        }

        return null;
    }
    // Сотрудники
    public Employee? AddEmployee(string employeeName, Company company) 
    {
        if (_factory == null || string.IsNullOrWhiteSpace(employeeName)) return null;
        else return _factory.CreateEmployee(employeeName, company);
    }
    public Employee? AddEmployee(string employeeName, int companyId) 
    {
        if (_factory == null || string.IsNullOrWhiteSpace(employeeName)) return null;
        else return _factory.CreateEmployee(employeeName, companyId);
    }
    public int AddEmployees(List<Employee> emplist, Company company) 
    {
        if (company == null) throw new ArgumentNullException(nameof(company));
        if (emplist == null) throw new ArgumentNullException(nameof(emplist));
        company.Employees.Clear();

        foreach (var emp in emplist)
        {
            company.Employees.Add(emp);
        }
        return company.Employees.Count;
    }
    public Employee? UpdateEmployee(Employee employee, Company company) 
    {
        if (employee == null) throw new ArgumentNullException(nameof(employee));
        if (company == null) throw new ArgumentNullException(nameof(company));

        Employee nemp = company.Employees.FirstOrDefault(c => c.Id == employee.Id);
        if (nemp == null) return null;

        nemp.Name = employee.Name;
        return nemp;
    }
    public void RemoveEmployee(Employee employee, Company company) 
    {
        
        if (company is null || employee is null)
            return;

        Employee DelEmp = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (DelEmp is null) return;

        DelEmp.Company = null;        
        company.Employees.Remove(DelEmp);
    }
    public IEnumerable<Employee> GetEmployees(Company company) 
    {
        List<Employee> CopyEmployees = new List<Employee>();
        if (company == null) return CopyEmployees;

        foreach (Employee employee in company.Employees)
            CopyEmployees.Add(employee);
        return CopyEmployees;
    }
    public Employee? GetEmployee(int employeeId, int companyId) 
    {
        if(employeeId <= 0 || companyId <= 0)
            return null;
        var company = GetCompany(companyId);
        if (company is null)
            return null;
        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}

