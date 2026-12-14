using Payroll.Domain.Employees.Entities;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.UnitTests.Employees.Entities;

public class DepartmentTests
{
    [Fact]
    public void Create_WithValidName_TrimsAndSetsProperties()
    {
        var department = Department.Create("  Engineering  ");

        Assert.NotEqual(Guid.Empty, department.Id);
        Assert.Equal("Engineering", department.Name);
        Assert.Null(department.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespaceName_ThrowsDomainException(string name)
    {
        var exception = Assert.Throws<DomainException>(() => Department.Create(name));

        Assert.Equal("Department name is required.", exception.Message);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ThrowsDomainException()
    {
        var name = new string('D', Department.NameMaxLength + 1);

        var exception = Assert.Throws<DomainException>(() => Department.Create(name));

        Assert.Equal($"Department name cannot exceed {Department.NameMaxLength} characters.", exception.Message);
    }

    [Fact]
    public void Rename_WithValidName_UpdatesNameAndTimestamp()
    {
        var department = Department.Create("HR");

        department.Rename("People Operations");

        Assert.Equal("People Operations", department.Name);
        Assert.NotNull(department.UpdatedAtUtc);
    }
}
