namespace Application.Feature.Design.Command
{
    public class FetchCurrencyBundleDefinitionCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        #endregion

        public FetchCurrencyBundleDefinitionCommand(
            string userId)
        {
            UserID = userId;
        }

        #region Methods
        #endregion
    }
}