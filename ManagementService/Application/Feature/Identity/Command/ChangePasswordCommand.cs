using Contract.DTO.Feature.Identity.Command;

namespace Application.Feature.Identity.Command
{
    public class ChangePasswordCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public ChangePasswordDTO DTO { get; }
        #endregion

        public ChangePasswordCommand(
            string userId,
            ChangePasswordDTO dto)
        {
            UserID = userId;
            DTO = dto;
        }

        #region Methods
        #endregion
    }
}