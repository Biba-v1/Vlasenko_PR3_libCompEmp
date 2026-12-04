namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        var company = new Company("test", 1);

        var result = repo.AddEmployee("Name", company);

        Assert.Null(result);
    }
    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesAndLinksCorrectly()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company);

        Assert.NotNull(emp1);
        Assert.Equal("Name", emp1.Name);
        Assert.Equal(emp1.CompanyId, company.Id);
        Assert.Equal(emp1.Company, company);
        Assert.Contains(emp1, company.Employees);
    }
    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinksCorrectly()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);

        Assert.NotNull(emp1);
        Assert.Contains(emp1, company.Employees);
        Assert.Equal(emp1.CompanyId, company.Id);
    }

    [Fact]
    public void AddMultipleEmployees_GeneratesInternalIncrementalIds()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);
        var emp2 = repo.AddEmployee("naem", company);

        Assert.Equal(1, emp1.Id);
        Assert.Equal(2, emp2.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsCorrectList()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);
        var emp2 = repo.AddEmployee("naem", company);

        var result = repo.GetEmployees(company);
        Assert.Equal(2, result.Count());
    }
    [Fact]
    public void GetEmployee_ByValidIds_ReturnsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);
        var emp2 = repo.AddEmployee("naem", company);

        var result = repo.GetEmployee(emp1.Id, company.Id);

        Assert.Equal(result.Id, emp1.Id);
        Assert.Equal(result.Name, emp1.Name);
    }
    [Fact]
    public void GetEmployee_ByInvalidIds_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);
        var emp2 = repo.AddEmployee("naem", company);
        
        var r = repo.GetEmployee(0, company.Id);
        var res = repo.GetEmployee(emp1.Id, 0);
        var result = repo.GetEmployee(-1, -1);

        Assert.Null(result);
        Assert.Null(res);
        Assert.Null(r);
    }

    [Fact]
    public void UpdateEmployee_ChangesNameCorrectly()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);
        emp1.Name = "naem";

        var res = repo.UpdateEmployee(emp1, company);

        Assert.Equal("naem", res.Name);
        Assert.Equal(emp1.Id, res.Id);
    }

    [Fact]
    public void RemoveEmployee_DeletesFromCompanyCollection()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        var emp1 = repo.AddEmployee("Name", company.Id);
        var emp2 = repo.AddEmployee("naem", company);

        repo.RemoveEmployee(emp1, company);

        Assert.DoesNotContain(emp1, company.Employees);
        Assert.Null(emp1.Company);
    }
}