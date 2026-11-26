namespace Application.Feature.Design.Command
{
    public class DeleteCurrencyBundleDefinitionCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public string ID { get; }
        #endregion

        public DeleteCurrencyBundleDefinitionCommand(
            string userId,
            string id)
        {
            UserID = userId;
            ID = id;
        }

        #region Methods
        #endregion
    }
}