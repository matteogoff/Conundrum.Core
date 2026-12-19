namespace Conundrum.Model
{
    [Serializable]
    public class Rotor : IContainerCollection
    {
        const string COLLECTION_NAME = "Rotors";

        /// <summary>
        /// Gets or sets the unique identifier for the object.
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        ///  The name of the rotor, accessible publicly for identification purposes.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        // The character mapping of the rotor, defining its substitution logic.
        /// </summary>
        public string Map { get; set; } = string.Empty;

        /// <summary>
        // The notches on the rotor, indicating positions where turnover occurs.
        /// </summary>
        public string Notches { get; set; } = string.Empty;

        // Implementation of IContainerCollection.CollectionName
        public string CollectionName { get; } = COLLECTION_NAME;
    }
}
