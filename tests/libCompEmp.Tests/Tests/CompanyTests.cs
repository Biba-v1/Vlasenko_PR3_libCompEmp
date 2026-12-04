namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_NullFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());

        var result = repo.AddCompany("test");

        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_NotNullFactory_CreatesCorrectlyAndAddsToContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test");
        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Contains(company, context.Companies);
    }

    [Fact]
    public void AddMultipleCompanies_GeneratesIncrementalId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("test 1");
        var company2 = repo.AddCompany("test 2");
        var company3 = repo.AddCompany("test 3");

        Assert.Equal(1, company1.Id);
        Assert.Equal(2, company2.Id);
        Assert.Equal(3, company3.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllAddedCompanies()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("test 1");
        var company2 = repo.AddCompany("test 2");

        var result = repo.GetCompanies();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetCompany_ByValidId_ReturnsCorrectCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("test 1");
        var result = repo.GetCompany(company1.Id);

        Assert.Equal(result.Id, company1.Id);
        Assert.Equal(result.Name, company1.Name);
    }

    [Fact]
    public void GetCompany_ByInvalidId_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var result = repo.GetCompany(-1);
        var res = repo.GetCompany(0);

        Assert.Null(result);
        Assert.Null(res);
    }

    [Fact]
    public void UpdateCompany_ChangesNameAndKeepsId()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("test 1");
        company1.Name = "testik";
        var result = repo.UpdateCompany(company1);

        Assert.NotEqual("test 1", company1.Name);
        Assert.Equal("testik", result.Name);
        Assert.Equal(result.Id, company1.Id);
    }

    [Fact]
    public void RemoveCompany_DeletesFromContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("test 1");
        var e1 = repo.AddEmployee("naem", company);

        repo.RemoveCompany(company);
        Assert.Null(e1.Company);
        Assert.DoesNotContain(company, context.Companies);
        Assert.Null(repo.GetCompany(company.Id));
    }
}