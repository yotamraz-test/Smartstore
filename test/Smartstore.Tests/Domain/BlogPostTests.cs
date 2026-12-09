using NUnit.Framework;
using Smartstore.Test.Common;
using Smartstore.Test.Common.Stubs;

namespace Smartstore.Tests.Domain;

[TestFixture]
public class BlogPostTests
{
    [Test]
    [Ignore("Restored in milestone 5: Blog domain (BlogPost entity and ParseTags extension)")]
    public void Can_parse_tags()
    {
        var blogPost = new StubBlogPost
        {
            Tags = "tag1, tag2, tag 3 4,  "
        };

        var tags = blogPost.ParseTags();
        tags.Length.ShouldEqual(3);
        tags[0].ShouldEqual("tag1");
        tags[1].ShouldEqual("tag2");
        tags[2].ShouldEqual("tag 3 4");
    }
}
