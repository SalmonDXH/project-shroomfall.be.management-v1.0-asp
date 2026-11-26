namespace Application.Feature.Payment.Command
{
    public class HandlePaymentWebhookCommand
    {
        #region Attributes
        #endregion

        #region Properties
        // Unmodified request body: the signature is checked against it exactly as payOS sent it.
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