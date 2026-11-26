using Contract.DTO.Feature.Design.Command;

namespace Application.Feature.Design.Command
{
    public class CreateCurrencyBundleDefinitionCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public UpsertCurrencyBundleDefinitionDTO DTO { get; }
        #endregion

        public CreateCurrencyBundleDefinitionCommand(
            string userId,
            UpsertCurrencyBundleDefinitionDTO dto)
        {
            UserID = userId;
            DTO = dto;
        }

        #region Methods
        #endregion
    }
}