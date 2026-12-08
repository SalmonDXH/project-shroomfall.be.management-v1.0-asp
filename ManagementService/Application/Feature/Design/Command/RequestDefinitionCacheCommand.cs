namespace Application.Feature.Design.Command
{
    public class RequestDefinitionCacheCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public CancellationToken CancellationToken { get; }
        public bool FullResync { get; } 
        #endregion

        public RequestDefinitionCacheCommand(
            CancellationToken cancellationToken,
            bool fullResync = false)
        {
            CancellationToken = cancellationToken;
            FullResync = fullResync;
        }

        #region Methods
        #endregion
    }
}