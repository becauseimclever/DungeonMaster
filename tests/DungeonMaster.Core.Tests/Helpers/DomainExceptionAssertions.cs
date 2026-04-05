using DungeonMaster.Core.Exceptions;
using Shouldly;

namespace DungeonMaster.Core.Tests.Helpers;

internal static class DomainExceptionAssertions
{
    public static async Task ShouldThrowDomainExceptionAsync(Func<Task> action, string? containsMessage = null)
    {
        var ex = await Should.ThrowAsync<DomainException>(action);
        if (containsMessage != null)
        {
            ex.Message.ShouldContain(containsMessage);
        }
    }
}
