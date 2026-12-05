namespace Conundrum.Model
{
    [Serializable]
    public class CipherSetting : ICipherSetting
    {
        const string COLLECTION_NAME = "Ciphers";


        /// <summary>
        /// Gets or sets the unique identifier for the object.
        /// </summary>
        /// <remarks>A plain string so the model stays storage-agnostic; the persistence layer maps it to
        /// its native id type (e.g. a MongoDB ObjectId).</remarks>
        public string? Id { get; set; }

        /// <summary>
        /// The Date last used
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// The Cipher Machine type
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// The name of the cipher settings.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The summary of the cipher settings.
        /// </summary>
        public string? Summary { get; set; }

        /// <summary>
        /// The id of the user who owns the setting, or <see langword="null"/> for a preset template that is
        /// copied into each user's account rather than used directly.
        /// </summary>
        public string? OwnerUserId { get; set; }

        // Implementation of IContainerCollection.CollectionName
        public string CollectionName { get; } = COLLECTION_NAME;
    }
}
