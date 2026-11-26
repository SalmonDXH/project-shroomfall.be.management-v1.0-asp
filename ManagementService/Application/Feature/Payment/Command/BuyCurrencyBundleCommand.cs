namespace Application.Feature.Payment.Command
{
    public class BuyCurrencyBundleCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public string CurrencyBundleDefinitionID { get; }
        #endregion

        public BuyCurrencyBundleCommand(
            string userId,
            string currencyBundleDefinitionId)
        {
            UserID = userId;
            CurrencyBundleDefinitionID = currencyBundleDefinitionId;
        }

        #region Methods
        #endregion
    }
}