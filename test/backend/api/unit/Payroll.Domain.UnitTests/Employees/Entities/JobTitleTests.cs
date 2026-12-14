using Payroll.Domain.Employees.Entities;
using Payroll.SharedKernel.Exceptions;

namespace Payroll.Domain.UnitTests.Employees.Entities;

public class JobTitleTests
{
    [Fact]
    public void Create_WithValidTitle_TrimsAndSetsProperties()
    {
        var jobTitle = JobTitle.Create("  Senior Software Engineer  ");

        Assert.NotEqual(Guid.Empty, jobTitle.Id);
        Assert.Equal("Senior Software Engineer", jobTitle.Title);
        Assert.Null(jobTitle.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespaceTitle_ThrowsDomainException(string title)
    {
        var exception = Assert.Throws<DomainException>(() => JobTitle.Create(title));

        Assert.Equal("Job title is required.", exception.Message);
    }

    [Fact]
    public void Create_WithTitleExceedingMaxLength_ThrowsDomainException()
    {
        var title = new string('J', JobTitle.TitleMaxLength + 1);

        var exception = Assert.Throws<DomainException>(() => JobTitle.Create(title));

        Assert.Equal($"Job title cannot exceed {JobTitle.TitleMaxLength} characters.", exception.Message);
    }

    [Fact]
    public void Rename_WithValidTitle_UpdatesTitleAndTimestamp()
    {
        var jobTitle = JobTitle.Create("Developer");

        jobTitle.Rename("Staff Engineer");

        Assert.Equal("Staff Engineer", jobTitle.Title);
        Assert.NotNull(jobTitle.UpdatedAtUtc);
    }
}
