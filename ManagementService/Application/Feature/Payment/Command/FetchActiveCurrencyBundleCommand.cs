namespace Application.Feature.Payment.Command
{
    public class FetchActiveCurrencyBundleCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        #endregion

        public FetchActiveCurrencyBundleCommand(
            string userId)
        {
            UserID = userId;
        }

        #region Methods
        #endregion
    }
}