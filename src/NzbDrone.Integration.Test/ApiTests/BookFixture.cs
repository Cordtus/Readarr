using System.Net;
using NzbDrone.Core.Books;
using NUnit.Framework;
using Readarr.Api.V1.Author;
using Readarr.Api.V1.Books;

namespace NzbDrone.Integration.Test.ApiTests
{
    [TestFixture]
    public class BookFixture : IntegrationTest
    {
        [Test]
        [Order(0)]
        public void add_book_with_invalid_author_should_return_badrequest()
        {
            // Regression: DryIoc auto-resolves every concrete type, so .NET 10's
            // binding-source inference bound POST bodies from DI instead of JSON,
            // leaving BookResource.Author null and the post validator throwing
            // NullReferenceException (500) instead of the validation errors (400).
            // An empty ForeignAuthorId fails validation only when the body is
            // actually deserialized, so the expected status pins the behavior.
            var book = new BookResource
            {
                ForeignBookId = "68086",
                ForeignEditionId = "68086",
                Title = "Binding Probe",
                Monitored = true,
                AnyEditionOk = true,
                AddOptions = new AddBookOptions { SearchForNewBook = false },
                Author = new AuthorResource
                {
                    ForeignAuthorId = "",
                    AuthorName = "Binding Probe",
                    QualityProfileId = 1,
                    MetadataProfileId = 1,
                    RootFolderPath = AuthorRootFolder,
                    Monitored = true,
                    AddOptions = new AddAuthorOptions
                    {
                        Monitor = NewItemMonitorTypes.New,
                        SearchForMissingBooks = false
                    }
                }
            };

            Books.InvalidPost(book, HttpStatusCode.BadRequest);
        }
    }
}
