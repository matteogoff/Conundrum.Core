namespace Conundrum.Model
{
    [Serializable]
    public class User : IContainerCollection
    {
        const string COLLECTION_NAME = "Users";

        /// <summary>
        /// Gets or sets the unique identifier for the object.
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// Gets or sets the Azure Active Directory Object Id for SSO linkage.
        /// </summary>
        public string AzureAdObjectId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's display name from Azure AD.
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's email address from Azure AD.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's profile picture URL from Azure AD.
        /// </summary>
        public string ProfilePictureUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets when the preset settings were copied into the user's account, or <see langword="null"/> if they have not been.
        /// </summary>
        public DateTimeOffset? PresetsCopiedAt { get; set; }

        // Implementation of IContainerCollection.CollectionName
        public string CollectionName { get; } = COLLECTION_NAME;
    }
}
