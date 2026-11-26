using Contract.DTO.Feature.Design.Command;

namespace Application.Feature.Design.Command
{
    public class UpdateCurrencyBundleDefinitionCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public string ID { get; }
        public UpsertCurrencyBundleDefinitionDTO DTO { get; }
        #endregion

        public UpdateCurrencyBundleDefinitionCommand(
            string userId,
            string id,
            UpsertCurrencyBundleDefinitionDTO dto)
        {
            UserID = userId;
            ID = id;
            DTO = dto;
        }

        #region Methods
        #endregion
    }
}