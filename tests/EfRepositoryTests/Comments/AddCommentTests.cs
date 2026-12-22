using AirWeb.Domain.Compliance.Comments;
using AirWeb.Domain.Compliance.ComplianceEntities.Fces;
using AirWeb.Domain.Core.Entities;
using AirWeb.TestData.Compliance;
using AirWeb.TestData.SampleData;

namespace EfRepositoryTests.Comments;

public class AddCommentTests
{
    [Test]
    public async Task AddComment_AddsComment()
    {
        // Arrange
        await using var repositoryHelper = await RepositoryHelper.CreateAsync();
        var repository = repositoryHelper.GetFceRepository();
        var commentRepository = repositoryHelper.GetFceCommentRepository();

        var id = FceData.GetData.First().Id;
        var newComment = new FceComment(new Comment(SampleText.ValidName, null), id);

        // Act
        await commentRepository.AddCommentAsync(id, newComment);

        // Assert
        repository.ClearChangeTracker();
        var itemInRepo = await repository.GetAsync(id, IFceRepository.IncludeComments);

        itemInRepo.Comments.OrderByDescending(comment => comment.CommentedAt).First()
            .Should().BeEquivalentTo(newComment);
    }
}
