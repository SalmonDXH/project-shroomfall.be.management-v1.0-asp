namespace Application.Feature.Design.Command
{
    public class RequestDefinitionCacheCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public CancellationToken CancellationToken { get; }
        #endregion

        public RequestDefinitionCacheCommand(
            CancellationToken cancellationToken)
        {
            CancellationToken = cancellationToken;
        }

        #region Methods
        #endregion
    }
}