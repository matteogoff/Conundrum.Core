using Conundrum.Enigma.Catalog;

namespace Conundrum.Enigma.Test.Unit
{
    /// <summary>
    /// What the catalog tells a reader, besides the wirings.
    /// </summary>
    public class EnigmaCatalogTests
    {
        [Fact]
        public void About_HasASentenceAndAParagraph()
        {
            // Act
            var about = EnigmaCatalog.About;

            // Assert: the sentence fits a card, and the paragraph is the 60 to 80 words the form has room for.
            Assert.InRange(about.Summary.Split(' ').Length, 5, 20);
            Assert.InRange(about.Description.Split(' ').Length, 55, 85);
            Assert.EndsWith(".", about.Summary);
            Assert.EndsWith(".", about.Description);
        }

        [Fact]
        public void Models_EachHaveAGroupAndANote()
        {
            // Act & Assert
            Assert.All(EnigmaCatalog.Models, model =>
            {
                Assert.False(string.IsNullOrWhiteSpace(model.Group), model.Id);
                Assert.EndsWith(".", model.Note);
            });
        }

        [Fact]
        public void Models_AreInFourGroups()
        {
            // Act
            var groups = EnigmaCatalog.Models.Select(m => m.Group).Distinct();

            // Assert: in the order a list shows them.
            Assert.Equal(new[] { "Army and Air Force", "Navy", "Commercial", "Counter machines" }, groups);
        }
    }
}
