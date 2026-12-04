namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullIntegration()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company1 = repo.AddCompany("Micros");
        var company2 = repo.AddCompany("Gigle");
        var company3 = repo.AddCompany("Vaflex");

        var empMic1 = repo.AddEmployee("Pablo", company1.Id);
        var empMic2 = repo.AddEmployee("Flop", company1);

        var empGigle1 = repo.AddEmployee("Anna", company2.Id);
        var empGigle2 = repo.AddEmployee("Vladislav", company2);

        var empVaflex1 = repo.AddEmployee("Eskobar", company3.Id);
        var empVaflex2 = repo.AddEmployee("Napoleon", company3);

        Assert.Contains(company1, context.Companies);
        Assert.Contains(company2, context.Companies);
        Assert.Contains(company3, context.Companies);

        Assert.Equal(company1.Id, empMic1.CompanyId);
        Assert.Equal(company1.Id, empMic2.CompanyId);

        Assert.Equal(company2.Id, empGigle1.CompanyId);
        Assert.Equal(company2.Id, empGigle2.CompanyId);

        Assert.Equal(company3.Id, empVaflex1.CompanyId);
        Assert.Equal(company3.Id, empVaflex2.CompanyId);


        Assert.Equal(company1, repo.GetCompany(company1.Id));
        Assert.Equal(empMic1, repo.GetEmployee(empMic1.Id, company1.Id));
        Assert.Equal(company3.Employees, repo.GetEmployees(company3));
    }

    [Fact]
    public void RemoveCompany_CAscadesAndBreaksLinksWithEmp()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company3 = repo.AddCompany("Vaflex");

        var empVaflex1 = repo.AddEmployee("Eskobar", company3.Id);
        var empVaflex2 = repo.AddEmployee("Napoleon", company3);

        repo.RemoveCompany(company3);

        Assert.Null(repo.GetCompany(company3.Id));
        Assert.Null(repo.GetEmployee(empVaflex1.Id, company3.Id));
        Assert.Null(empVaflex1.Company);
        Assert.Null(empVaflex2.Company);
    }
}