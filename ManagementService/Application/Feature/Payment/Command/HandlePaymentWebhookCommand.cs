namespace Application.Feature.Payment.Command
{
    public class HandlePaymentWebhookCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string RawBody { get; }
        #endregion

        public HandlePaymentWebhookCommand(
            string rawBody)
        {
            RawBody = rawBody;
        }

        #region Methods
        #endregion
    }
}